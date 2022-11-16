using System;
using System.Collections.Generic;
using UnityEngine;
using Yarn;

namespace LBoL.Core.Dialogs;

public sealed class DialogStorage : IVariableStorage
{
	private Dictionary<string, object> _storage = new Dictionary<string, object>();

	public void SetValue(string variableName, string stringValue)
	{
		_storage[variableName] = stringValue;
	}

	public void SetValue(string variableName, float floatValue)
	{
		_storage[variableName] = floatValue;
	}

	public void SetValue(string variableName, bool boolValue)
	{
		_storage[variableName] = boolValue;
	}

	public bool TryGetValue<T>(string variableName, out T result)
	{
		if (_storage.TryGetValue(variableName, out var value))
		{
			if (!(value is T val))
			{
				throw new ArgumentException($"Variable {variableName} is present, but is of type {value.GetType()}, not {typeof(T)}");
			}
			result = val;
			return true;
		}
		result = default;
		return false;
	}

	public void Clear()
	{
		_storage.Clear();
	}

	public string Save()
	{
		return JsonUtility.ToJson(_storage);
	}

	public static DialogStorage Restore(string json)
	{
		return new DialogStorage
		{
			_storage = JsonUtility.FromJson<Dictionary<string, object>>(json)
		};
	}
}
