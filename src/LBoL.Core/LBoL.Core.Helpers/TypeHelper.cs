using System;
using System.ComponentModel;
using JetBrains.Annotations;
using YamlDotNet.RepresentationModel;

namespace LBoL.Core.Helpers;

internal static class TypeHelper
{
	public static bool IsNullableType(Type type)
	{
		if (type.IsGenericType)
		{
			return type.GetGenericTypeDefinition() == typeof(Nullable<>);
		}
		return false;
	}

	public static Type GetNullableUnderlyingType(Type type)
	{
		return type.GetGenericArguments()[0];
	}

	public static object GetConvertedValue(Type type, [NotNull] YamlNode value)
	{
		if (IsNullableType(type))
		{
			return GetConvertedValue(GetNullableUnderlyingType(type), value);
		}
		if (type.IsArray)
		{
			if (!(value is YamlSequenceNode yamlSequenceNode))
			{
				return null;
			}
			Type elementType = type.GetElementType();
			Array array = Array.CreateInstance(elementType, yamlSequenceNode.Children.Count);
			for (int i = 0; i < array.Length; i++)
			{
				array.SetValue(GetConvertedValue(elementType, yamlSequenceNode.Children[i]), i);
			}
			return array;
		}
		if (type.IsInstanceOfType(value))
		{
			return value;
		}
		TypeConverter converter = TypeDescriptor.GetConverter(value.GetType());
		if (converter.CanConvertTo(type))
		{
			return converter.ConvertTo(value, type);
		}
		return null;
	}
}
