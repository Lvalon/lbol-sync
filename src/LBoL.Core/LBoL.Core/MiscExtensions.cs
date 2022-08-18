using System;
using System.Text;
using Yarn;

namespace LBoL.Core;

public static class MiscExtensions
{
	public static T GetValue<T>(this IVariableStorage storage, string name)
	{
		if (!storage.TryGetValue<T>(name, out var result))
		{
			throw new ArgumentException("Cannot get variable " + name);
		}
		return result;
	}

	public static T GetValueOrDefault<T>(this IVariableStorage storage, string name, T defaultValue)
	{
		if (!storage.TryGetValue<T>(name, out var result))
		{
			return defaultValue;
		}
		return result;
	}

	public static StringBuilder AppendWithColor(this StringBuilder builder, string color, params string[] values)
	{
		builder.Append("<color=").Append(color).Append(">");
		foreach (string value in values)
		{
			builder.Append(value);
		}
		builder.Append("</color>");
		return builder;
	}
}
