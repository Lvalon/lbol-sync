using System;
using System.Collections.Generic;
using System.Reflection;
using LBoL.Base;
using LBoL.Core.Helpers;
using UnityEngine;

namespace LBoL.Core;

internal class GameEntityDescriptionWrapper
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

	public GameEntityDescriptionWrapper(GameEntity entity)
	{
		_entity = entity;
		Type type = entity.GetType();
		if (!ValueGetterTable.TryGetValue(type, out _valueGetter))
		{
			_valueGetter = new ValueGetter(type);
			ValueGetterTable.Add(type, _valueGetter);
		}
	}

	protected virtual object Decorate(object obj)
	{
		if (obj is ManaGroup mana)
		{
			return UiUtils.ManaGroupToText(mana);
		}
		if (obj is BaseManaGroup baseManaGroup)
		{
			return UiUtils.BaseManaGroupToText(baseManaGroup.Value);
		}
		if (obj is int num)
		{
			return UiUtils.WrapByColor(num.ToString(), GlobalConfig.NormalColor);
		}
		return obj;
	}

	public object Get(string key)
	{
		return Decorate(_valueGetter.Get(_entity, key));
	}
}
