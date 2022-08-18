using System;
using System.Collections.Generic;

namespace LBoL.Core;

public static class RuntimeFormatterExtensions
{
	public static string RuntimeFormat<T>(this string format, IDictionary<string, T> dict)
	{
		return new RuntimeFormatter(format).Format(dict);
	}

	public static string RuntimeFormat(this string format, Func<string, object> valueGetter)
	{
		return new RuntimeFormatter(format).Format(valueGetter);
	}

	internal static string RuntimeFormat(this string format, GameEntityDescriptionWrapper descriptionWrapper)
	{
		return new RuntimeFormatter(format).Format(descriptionWrapper);
	}

	public static string RuntimeFormat(this string format, object obj)
	{
		return new RuntimeFormatter(format).Format(obj);
	}
}
