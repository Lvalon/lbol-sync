using System;
using System.Text;
using UnityEngine;

namespace LBoL.Core;

public static class StringDecorator
{
	private static int ReadSegment(string source, int i, StringBuilder builder, char end, Color defaultColor)
	{
		int length = source.Length;
		if (i <= length && source[i] == end)
		{
			builder.Append(end);
			return i;
		}
		if (i + 2 <= length && source[i + 1] == ':')
		{
			if (!GlobalConfig.ColorCodeTable.TryGetValue(source[i], out var value))
			{
				value = defaultColor;
				Debug.LogError($"Cannot find custom color code: {source[i]}");
			}
			builder.Append("<color=#").Append(ColorUtility.ToHtmlStringRGBA(value)).Append('>');
			i += 2;
		}
		else
		{
			builder.Append("<color=#").Append(ColorUtility.ToHtmlStringRGBA(defaultColor)).Append('>');
		}
		while (true)
		{
			if (i == length)
			{
				throw new ArgumentException("Invalid decorate source '(" + source.Replace("\n", "\\n") + ")': missing close tag");
			}
			if (source[i] == end)
			{
				break;
			}
			builder.Append(source[i]);
			i++;
		}
		builder.Append("</color>");
		return i;
	}

	public static string Decorate(string source, Color keywordColor)
	{
		try
		{
			int i = 0;
			int length = source.Length;
			StringBuilder stringBuilder = new StringBuilder();
			for (; i < length; i++)
			{
				char c = source[i];
				if (c == '|')
				{
					i = ReadSegment(source, i + 1, stringBuilder, '|', keywordColor);
				}
				else
				{
					stringBuilder.Append(c);
				}
			}
			return stringBuilder.ToString();
		}
		catch (Exception ex)
		{
			Debug.LogError("[StringDecorator] Failed to decorate '" + source + "': " + ex.Message);
			return "<Error>";
		}
	}

	public static string Decorate(string source)
	{
		return Decorate(source, GlobalConfig.DefaultKeywordColor);
	}

	public static string GetEntityName(string rawName)
	{
		return "<color=#" + ColorUtility.ToHtmlStringRGBA(GlobalConfig.EntityColor) + ">" + rawName + "</color>";
	}
}
