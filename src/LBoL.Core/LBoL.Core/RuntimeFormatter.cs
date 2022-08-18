using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Reflection;
using System.Text;
using JetBrains.Annotations;
using UnityEngine;

namespace LBoL.Core;

public class RuntimeFormatter
{
	private abstract class Segment
	{
		public abstract string Shoot(Func<string, object> getter);

		public abstract void Shoot(StringBuilder builder, Func<string, object> getter);
	}

	private class StringSegment : Segment
	{
		private readonly string _content;

		public StringSegment(string content)
		{
			_content = content;
		}

		public override string Shoot(Func<string, object> getter)
		{
			return _content;
		}

		public override void Shoot(StringBuilder builder, Func<string, object> getter)
		{
			builder.Append(_content);
		}
	}

	private class ObjectSegment : Segment
	{
		private readonly string _key;

		private readonly int _width;

		private readonly bool _leftJustify;

		[MaybeNull]
		private readonly string _format;

		public ObjectSegment(string key, int width, bool leftJustify, [MaybeNull] string format)
		{
			_key = key;
			_width = width;
			_leftJustify = leftJustify;
			_format = format;
		}

		public override string Shoot(Func<string, object> getter)
		{
			object obj = getter(_key);
			string text = ((obj is IFormattable formattable) ? formattable.ToString(_format, null) : (obj?.ToString() ?? string.Empty));
			int totalWidth = _width - text.Length;
			if (!_leftJustify)
			{
				return text.PadLeft(totalWidth);
			}
			return text.PadRight(totalWidth);
		}

		public override void Shoot(StringBuilder builder, Func<string, object> getter)
		{
			object obj = getter(_key);
			string text = ((obj is IFormattable formattable) ? formattable.ToString(_format, null) : (obj?.ToString() ?? string.Empty));
			int num = _width - text.Length;
			if (!_leftJustify && num > 0)
			{
				builder.Append(' ', num);
			}
			builder.Append(text);
			if (_leftJustify && num > 0)
			{
				builder.Append(' ', num);
			}
		}
	}

	private readonly List<Segment> _segments = new List<Segment>();

	public RuntimeFormatter([JetBrains.Annotations.NotNull] string format)
	{
		int num = 0;
		int length = format.Length;
		StringBuilder stringBuilder = new StringBuilder();
		while (true)
		{
			char c;
			if (num < length)
			{
				c = format[num];
				num++;
				if (c == '}')
				{
					if (num >= length || format[num] != '}')
					{
						throw FormatError(format);
					}
					num++;
				}
				if (c == '{')
				{
					if (num >= length || format[num] != '{')
					{
						_segments.Add(new StringSegment(stringBuilder.ToString()));
						stringBuilder = new StringBuilder();
						num--;
						goto IL_0098;
					}
					num++;
				}
				stringBuilder.Append(c);
				continue;
			}
			goto IL_0098;
			IL_0098:
			if (num == length)
			{
				if (stringBuilder.Length > 0)
				{
					_segments.Add(new StringSegment(stringBuilder.ToString()));
				}
				break;
			}
			num++;
			if (num == length)
			{
				throw FormatError(format);
			}
			c = format[num];
			if (c == ',' || c == ':' || c == '}')
			{
				throw FormatError(format);
			}
			StringBuilder stringBuilder2 = new StringBuilder();
			do
			{
				stringBuilder2.Append(c);
				num++;
				if (num == length)
				{
					throw FormatError(format);
				}
				c = format[num];
			}
			while (c != ',' && c != ':' && c != '}');
			for (; num < length; num++)
			{
				if ((c = format[num]) != ' ')
				{
					break;
				}
			}
			bool leftJustify = false;
			int num2 = 0;
			if (c == ',')
			{
				for (num++; num < length && format[num] == ' '; num++)
				{
				}
				if (num == length)
				{
					throw FormatError(format);
				}
				c = format[num];
				if (c == '-')
				{
					leftJustify = true;
					num++;
					if (num == length)
					{
						throw FormatError(format);
					}
					c = format[num];
				}
				if (c < '0' || c > '9')
				{
					throw FormatError(format);
				}
				do
				{
					num2 = num2 * 10 + c - 48;
					num++;
					if (num == length)
					{
						throw FormatError(format);
					}
					c = format[num];
				}
				while (c >= '0' && c <= '9' && num2 < 1000000);
			}
			for (; num < length; num++)
			{
				if ((c = format[num]) != ' ')
				{
					break;
				}
			}
			StringBuilder stringBuilder3 = null;
			if (c == ':')
			{
				num++;
				while (true)
				{
					if (num == length)
					{
						throw FormatError(format);
					}
					c = format[num];
					num++;
					if (c == '{')
					{
						if (num >= length || format[num] != '{')
						{
							throw FormatError(format);
						}
						num++;
					}
					else if (c == '}')
					{
						if (num >= length || format[num] != '}')
						{
							break;
						}
						num++;
					}
					if (stringBuilder3 == null)
					{
						stringBuilder3 = new StringBuilder();
					}
					stringBuilder3.Append(c);
				}
				num--;
			}
			if (c != '}')
			{
				throw FormatError(format);
			}
			num++;
			_segments.Add(new ObjectSegment(stringBuilder2.ToString(), num2, leftJustify, stringBuilder3?.ToString()));
		}
	}

	private FormatException FormatError(string content)
	{
		return new FormatException("Invalid format string: " + content);
	}

	public string Format<T>(IDictionary<string, T> dict)
	{
		return Format((string key) => dict[key]);
	}

	public string Format(Func<string, object> valueGetter)
	{
		if (_segments.Count == 0)
		{
			return string.Empty;
		}
		if (_segments.Count == 1)
		{
			return _segments[0].Shoot(valueGetter);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Segment segment in _segments)
		{
			segment.Shoot(stringBuilder, valueGetter);
		}
		return stringBuilder.ToString();
	}

	internal string Format(GameEntityDescriptionWrapper descriptionWrapper)
	{
		return Format(descriptionWrapper.Get);
	}

	public string Format(object obj)
	{
		Type type = obj.GetType();
		return Format((string key) =>
		{
			PropertyInfo property = type.GetProperty(key);
			if (property != null)
			{
				return property.GetValue(obj);
			}
			FieldInfo field = type.GetField(key);
			if (field != null)
			{
				return field.GetValue(obj);
			}
			Debug.LogError("Property '" + key + "' not found when formatting '" + obj.GetType().Name + "' with key '" + key + "'");
			return (object)null;
		});
	}

	public static string Format<T>(string format, IDictionary<string, T> dict)
	{
		return new RuntimeFormatter(format).Format(dict);
	}

	public static string Format(string format, Func<string, object> valueGetter)
	{
		return new RuntimeFormatter(format).Format(valueGetter);
	}

	public static string Format(string format, object obj)
	{
		return new RuntimeFormatter(format).Format(obj);
	}
}
