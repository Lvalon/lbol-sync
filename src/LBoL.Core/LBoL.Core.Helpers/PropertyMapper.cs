using System;
using System.Collections.Generic;
using System.Reflection;
using LBoL.Core.Attributes;
using YamlDotNet.RepresentationModel;

namespace LBoL.Core.Helpers;

internal class PropertyMapper<TAttribute> where TAttribute : PropertyAttribute
{
	private readonly List<Action<object>> _propertySetters = new List<Action<object>>();

	private static object DecorateValue(object value)
	{
		if (!(value is string source))
		{
			if (!(value is Array array))
			{
				if (value is Dictionary<string, object> dictionary)
				{
					Dictionary<string, object> dictionary2 = new Dictionary<string, object>();
					{
						foreach (var (key, value2) in dictionary)
						{
							dictionary2.Add(key, DecorateValue(value2));
						}
						return dictionary2;
					}
				}
				return value;
			}
			for (int i = 0; i < array.Length; i++)
			{
				array.SetValue(DecorateValue(array.GetValue(i)), i);
			}
			return array;
		}
		return StringDecorator.Decorate(source);
	}

	public static PropertyMapper<TAttribute> Empty(Type type, Action<PropertyInfo, object> defaultSetter)
	{
		return new PropertyMapper<TAttribute>(type, defaultSetter);
	}

	private PropertyMapper(Type type, Action<PropertyInfo, object> defaultSetter)
		: this(type, (YamlMappingNode)null, defaultSetter)
	{
	}

	public PropertyMapper(Type type, YamlMappingNode table, Action<PropertyInfo, object> defaultSetter)
	{
		PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic);
		foreach (PropertyInfo prop in properties)
		{
			TAttribute customAttribute = prop.GetCustomAttribute<TAttribute>(inherit: false);
			if (customAttribute == null)
			{
				continue;
			}
			object value = null;
			if (table != null && table.Children.TryGetValue(customAttribute.Name ?? prop.Name, out YamlNode value2))
			{
				value = TypeHelper.GetConvertedValue(prop.PropertyType, value2);
				if (customAttribute.IsDecorated)
				{
					value = DecorateValue(value);
				}
			}
			if (value != null)
			{
				_propertySetters.Add((object obj) =>
				{
					prop.SetValue(obj, value);
				});
			}
			else if (customAttribute.IsRequired && !TypeHelper.IsNullableType(prop.PropertyType))
			{
				_propertySetters.Add((object obj) =>
				{
					defaultSetter(prop, obj);
				});
			}
		}
	}

	public void SetProperties(object target)
	{
		foreach (Action<object> propertySetter in _propertySetters)
		{
			propertySetter(target);
		}
	}
}
