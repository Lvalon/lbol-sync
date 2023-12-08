using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.Linq;
using System.Reflection;
using System.Text;
using JetBrains.Annotations;
using UnityEngine;

namespace LBoL.Core;

public sealed class RuntimeFormatter
{
	private abstract class Segment
	{
		public abstract string Shoot(RuntimeFormatterArgmentHandler handler);

		public abstract void Shoot(StringBuilder builder, RuntimeFormatterArgmentHandler handler);
	}

	private class StringSegment : Segment
	{
		private readonly string _content;

		public StringSegment(string content)
		{
			_content = content;
		}

		public override string Shoot(RuntimeFormatterArgmentHandler handler)
		{
			return _content;
		}

		public override void Shoot(StringBuilder builder, RuntimeFormatterArgmentHandler handler)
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

		public override string Shoot(RuntimeFormatterArgmentHandler handler)
		{
			string text = handler(_key, _format) ?? string.Empty;
			int totalWidth = _width - text.Length;
			if (!_leftJustify)
			{
				return text.PadLeft(totalWidth);
			}
			return text.PadRight(totalWidth);
		}

		public override void Shoot(StringBuilder builder, RuntimeFormatterArgmentHandler handler)
		{
			string text = handler(_key, _format);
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
						goto IL_0097;
					}
					num++;
				}
				stringBuilder.Append(c);
				continue;
			}
			goto IL_0097;
			IL_0097:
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
			_segments.Add(new ObjectSegment(stringBuilder2.ToString(), num2, leftJustify, stringBuilder3?.ToString() ?? string.Empty));
		}
	}

	private static FormatException FormatError(string content)
	{
		return new FormatException("Invalid format string: " + content);
	}

	public string Format(RuntimeFormatterArgmentHandler argumentHandler)
	{
		if (_segments.Count == 0)
		{
			return string.Empty;
		}
		if (_segments.Count == 1)
		{
			return _segments[0].Shoot(argumentHandler);
		}
		StringBuilder stringBuilder = new StringBuilder();
		foreach (Segment segment in _segments)
		{
			segment.Shoot(stringBuilder, argumentHandler);
		}
		return Localization.Humanize(stringBuilder.ToString());
	}

	internal string Format(GameEntityFormatWrapper formatWrapper)
	{
		return Format(formatWrapper.Format);
	}

	public string Format(object obj)
	{
		Type type = obj.GetType();
		return Format((string key, string format) =>
		{
			PropertyInfo property = type.GetProperty(key);
			if (property != null)
			{
				return FormatArgument(property.GetValue(obj), format);
			}
			FieldInfo field = type.GetField(key);
			if (field != null)
			{
				return FormatArgument(field.GetValue(obj), format);
			}
			Debug.LogError("Property '" + key + "' not found when formatting '" + obj.GetType().Name + "' with key '" + key + "'");
			return string.Empty;
		});
	}

	public string SequenceFormat(params object[] args)
	{
		return Format((string key, string format) =>
		{
			if (!int.TryParse(key, out var result))
			{
				throw new ArgumentException("Invalid sequence format string");
			}
			if (result < 0 || result >= args.Length)
			{
				throw new ArgumentException("Element '" + key + "' not found when formatting with args [" + string.Join(", ", args.Select((object o) => o.ToString())) + "]'");
			}
			return FormatArgument(args[result], format);
		});
	}

	internal static string FormatArgument(object arg, string format)
	{
		if (arg == null)
		{
			return string.Empty;
		}
		if (format == null)
		{
			return arg.ToString() ?? string.Empty;
		}
		if (TryGetSpecialSubstitude(arg, format, out var substitude))
		{
			return ApplySubstitude(arg.ToString(), substitude);
		}
		if (arg is IFormattable formattable)
		{
			return formattable.ToString(format, null);
		}
		return arg.ToString() ?? string.Empty;
	}

	private static bool TryGetSubstitude(ReadOnlySpan<char> format, ReadOnlySpan<char> finding, [NotNullWhen(true)] out string output)
	{
		while (true)
		{
			format = format.TrimStart();
			if (format.Length == 0)
			{
				output = null;
				return false;
			}
			ReadOnlySpan<char> readOnlySpan;
			int num;
			if (format.StartsWith(finding, StringComparison.OrdinalIgnoreCase))
			{
				int length = finding.Length;
				if (length >= format.Length || format[length] != '=')
				{
					throw new ArgumentException("Invalid format " + new string(format));
				}
				length++;
				if (length >= format.Length)
				{
					throw new ArgumentException("Invalid format " + new string(format));
				}
				char c;
				if (format[length] == '"' || format[length] == '\'')
				{
					c = format[length];
					length++;
				}
				else
				{
					c = ' ';
				}
				int i;
				for (i = length; i < format.Length && format[i] != c; i++)
				{
				}
				if (i == format.Length && c != ' ')
				{
					throw new ArgumentException("Invalid format " + new string(format));
				}
				readOnlySpan = format;
				num = length;
				output = new string(readOnlySpan.Slice(num, i - num));
				return true;
			}
			int j;
			for (j = 0; j < format.Length && format[j] != '='; j++)
			{
			}
			if (j == format.Length)
			{
				output = null;
				return false;
			}
			j++;
			if (j == format.Length)
			{
				break;
			}
			char c2;
			if (format[j] == '"' || format[j] == '\'')
			{
				c2 = format[j];
				j++;
			}
			else
			{
				c2 = ' ';
			}
			for (; j < format.Length && format[j] != c2; j++)
			{
			}
			if (j < format.Length && format[j] == c2)
			{
				j++;
			}
			readOnlySpan = format;
			num = j;
			format = readOnlySpan.Slice(num, readOnlySpan.Length - num);
		}
		output = null;
		return false;
	}

	private static string GetPluralSubstitude(int num, ReadOnlySpan<char> format)
	{
		if (num < 0)
		{
			throw new ArgumentException($"Cannot substitude {num} in {new string(format)}");
		}
		string text = Localization.CardinalRule(num);
		if (text != null && TryGetSubstitude(format, text, out var output))
		{
			return output;
		}
		if (TryGetSubstitude(format, "other", out output))
		{
			return output;
		}
		throw new ArgumentException($"Cannot substitude {num} in '{new string(format)}'");
	}

	private static string GetOrdinalSubstitude(int num, ReadOnlySpan<char> format)
	{
		if (num < 0)
		{
			throw new ArgumentException($"Cannot substitude {num} in {new string(format)}");
		}
		string text = Localization.OrdinalRule(num);
		if (TryGetSubstitude(format, text ?? "other", out var output))
		{
			return output;
		}
		throw new ArgumentException($"Cannot substitude {num} in '{new string(format)}'");
	}

	internal static string GetSelectSubstitude(string content, ReadOnlySpan<char> format)
	{
		if (TryGetSubstitude(format, content, out var output))
		{
			return output;
		}
		throw new ArgumentException("Cannot substitude " + content + " in '" + new string(format) + "'");
	}

	internal static bool TryGetSpecialSubstitude(object arg, ReadOnlySpan<char> format, [NotNullWhen(true)] out string substitude)
	{
		if (format.StartsWith("plural ", StringComparison.OrdinalIgnoreCase))
		{
			if (!(arg is IConvertible convertible))
			{
				throw new InvalidOperationException($"Cannot substitude plural format '{new string(format)}' with arg {arg}");
			}
			int num = convertible.ToInt32(null);
			ReadOnlySpan<char> readOnlySpan = format;
			substitude = GetPluralSubstitude(num, readOnlySpan.Slice(7, readOnlySpan.Length - 7));
			return true;
		}
		if (format.StartsWith("cardinal ", StringComparison.OrdinalIgnoreCase))
		{
			if (!(arg is IConvertible convertible2))
			{
				throw new InvalidOperationException($"Cannot substitude cardinal format '{new string(format)}' with arg {arg}");
			}
			int num2 = convertible2.ToInt32(null);
			ReadOnlySpan<char> readOnlySpan = format;
			substitude = GetPluralSubstitude(num2, readOnlySpan.Slice(9, readOnlySpan.Length - 9));
			return true;
		}
		if (format.StartsWith("ordinal ", StringComparison.OrdinalIgnoreCase))
		{
			if (!(arg is IConvertible convertible3))
			{
				throw new InvalidOperationException($"Cannot substitude ordinal format '{new string(format)}' with arg {arg}");
			}
			int num3 = convertible3.ToInt32(null);
			ReadOnlySpan<char> readOnlySpan = format;
			substitude = GetOrdinalSubstitude(num3, readOnlySpan.Slice(8, readOnlySpan.Length - 8));
			return true;
		}
		if (format.StartsWith("select ", StringComparison.OrdinalIgnoreCase))
		{
			string text = arg.ToString();
			if (string.IsNullOrWhiteSpace(text))
			{
				throw new InvalidOperationException("Cannot substitude select format '" + new string(format) + "' with empty content");
			}
			ReadOnlySpan<char> readOnlySpan = format;
			substitude = GetSelectSubstitude(text, readOnlySpan.Slice(7, readOnlySpan.Length - 7));
			return true;
		}
		substitude = null;
		return false;
	}

	internal static string ApplySubstitude(string arg, string substitude)
	{
		int num = substitude.IndexOf('%');
		if (num >= 0)
		{
			string text = substitude.Substring(0, num);
			int num2 = num + 1;
			return text + arg + substitude.Substring(num2, substitude.Length - num2);
		}
		return substitude;
	}
}
