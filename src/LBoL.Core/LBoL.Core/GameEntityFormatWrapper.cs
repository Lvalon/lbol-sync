using System;
using System.Collections.Generic;
using System.Reflection;
using LBoL.Base;
using LBoL.Core.Helpers;
using UnityEngine;

namespace LBoL.Core;

internal class GameEntityFormatWrapper
{
	private class ValueGetter
	{
		private readonly Dictionary<string, Func<object, object>> _memberTable = new Dictionary<string, Func<object, object>>();

		public ValueGetter(Type type)
		{
			PropertyInfo[] properties = type.GetProperties(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetProperty);
			foreach (PropertyInfo property in properties)
			{
				if (property.CanRead)
				{
					_memberTable.TryAdd(property.Name, (object obj) => property.GetMethod.Invoke(obj, null));
				}
			}
			FieldInfo[] fields = type.GetFields(BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.GetField);
			foreach (FieldInfo field in fields)
			{
				_memberTable.TryAdd(field.Name, (object obj) => field.GetValue(obj));
			}
		}

		public object Get(object obj, string key)
		{
			if (_memberTable.TryGetValue(key, out var value))
			{
				return value(obj);
			}
			Debug.LogWarning("<" + obj.GetType().Name + ">.<" + key + "> not found");
			return null;
		}
	}

	private static readonly Dictionary<Type, ValueGetter> ValueGetterTable = new Dictionary<Type, ValueGetter>();

	private readonly ValueGetter _valueGetter;

	private readonly GameEntity _entity;

	public GameEntityFormatWrapper(GameEntity entity)
	{
		_entity = entity;
		Type type = entity.GetType();
		if (!ValueGetterTable.TryGetValue(type, out _valueGetter))
		{
			_valueGetter = new ValueGetter(type);
			ValueGetterTable.Add(type, _valueGetter);
		}
	}

	protected virtual object GetArgument(string key)
	{
		object obj = _valueGetter.Get(_entity, key);
		if (obj != null)
		{
			return obj;
		}
		if (RuntimeFormatter.BuiltinVariables.TryGetValue(key, out var value))
		{
			return value();
		}
		return null;
	}

	protected virtual string FormatArgument(object arg, string format)
	{
		if (arg is ManaGroup mana)
		{
			return UiUtils.ManaGroupToText(mana, loopOrder: false);
		}
		if (arg is BaseManaGroup baseManaGroup)
		{
			return UiUtils.BaseManaGroupToText(baseManaGroup.Value);
		}
		if (arg is UnitName unitName)
		{
			if (format == null)
			{
				return unitName.ToString("cs");
			}
			if (!format.Contains('c'))
			{
				format += "c";
			}
			if (!format.Contains('s') && !format.Contains('f'))
			{
				format += "s";
			}
			return unitName.ToString(format);
		}
		if (arg is int num)
		{
			return WrappedFormatNumber(num, num, format);
		}
		return FallbackFormat(arg, format);
	}

	protected static string FallbackFormat(object obj, string format)
	{
		return RuntimeFormatter.FormatArgument(obj, format);
	}

	protected static string WrappedFormatNumber(int baseValue, int value, string format)
	{
		Color color;
		if (value > baseValue)
		{
			color = GlobalConfig.IncreaseColor;
		}
		else
		{
			color = ((value >= baseValue) ? GlobalConfig.NormalColor : GlobalConfig.DecreaseColor);
		}
		if (format == null)
		{
			return UiUtils.WrapByColor(value.ToString(), color);
		}
		if (RuntimeFormatter.TryGetSpecialSubstitude(value, format, out var substitude))
		{
			return RuntimeFormatter.ApplySubstitude(UiUtils.WrapByColor(value.ToString(), color), substitude);
		}
		return UiUtils.WrapByColor(value.ToString(format, null), color);
	}

	public string Format(string key, string format)
	{
		return FormatArgument(GetArgument(key), format);
	}
}
