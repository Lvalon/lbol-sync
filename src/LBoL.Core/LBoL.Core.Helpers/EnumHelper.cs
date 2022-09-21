using System;
using System.Linq;

namespace LBoL.Core.Helpers;

public static class EnumHelper<T> where T : struct, Enum
{
	public static string GetName(T value)
	{
		return Enum.GetName(typeof(T), value);
	}

	public static string[] GetNames()
	{
		return Enum.GetNames(typeof(T));
	}

	public static Type GetUnderlyingType()
	{
		return Enum.GetUnderlyingType(typeof(T));
	}

	public static T[] GetValues()
	{
		return Enum.GetValues(typeof(T)).Cast<T>().ToArray();
	}

	public static T Parse(string value)
	{
		return (T)Enum.Parse(typeof(T), value);
	}

	public static T Parse(string value, bool ignoreCase)
	{
		return (T)Enum.Parse(typeof(T), value, ignoreCase);
	}

	public static T Max()
	{
		return GetValues().Max();
	}

	public static T Min()
	{
		return GetValues().Min();
	}
}
