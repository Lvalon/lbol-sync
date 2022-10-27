using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LBoL.Core;

internal static class TypeFactory<T> where T : class
{
	private static readonly Dictionary<string, Type> FullNameTypeDict = new Dictionary<string, Type>();

	private static readonly Dictionary<string, Type> TypeDict = new Dictionary<string, Type>();

	private static Dictionary<string, Dictionary<string, object>> _typeLocalizers;

	private static Dictionary<string, string> _failureTable;

	public static IEnumerable<Type> AllTypes => TypeDict.Values;

	private static T InternalCreateInstance(Type type)
	{
		T val = (T)Activator.CreateInstance(type);
		(val as IInitializable)?.Initialize();
		IVerifiable obj = val as IVerifiable;
		if (obj != null)
		{
			obj.Verify();
			return val;
		}
		return val;
	}

	public static void RegisterAssembly(Assembly assembly)
	{
		Type baseType = typeof(T);
		foreach (Type item in (from type in assembly.GetExportedTypes()
			where type.IsSealed && type.IsSubclassOf(baseType)
			select type).ToList())
		{
			FullNameTypeDict.Add(item.FullName, item);
			TypeDict.TryAdd(item.Name, item);
		}
	}

	public static async UniTask ReloadLocalizationTableAsync()
	{
		try
		{
			_typeLocalizers = await Localization.LoadTypeLocalizationTableAsync(typeof(T), AllTypes);
		}
		catch (Exception exception)
		{
			_typeLocalizers = new Dictionary<string, Dictionary<string, object>>();
			Debug.LogError("[Localization] Failed to load localization for " + typeof(T).Name);
			Debug.LogException(exception);
		}
		_failureTable = new Dictionary<string, string>();
	}

	internal static string LocalizeProperty(string id, string key, bool decorated, bool required)
	{
		if (_typeLocalizers.TryGetValue(id, out var value) && value.TryGetValue(key, out var value2))
		{
			if (value2 is string text)
			{
				if (!decorated)
				{
					return text;
				}
				return StringDecorator.Decorate(text);
			}
			if (!_failureTable.TryGetValue(id + "." + key, out var value3))
			{
				value3 = "<" + id + "." + key + ">(Error)";
				_failureTable.Add(id + "." + key, value3);
				Debug.LogError("[Localization:" + typeof(T).Name + "] " + id + "." + key + " (" + value2.GetType().Name + ") is not string");
			}
			return value3;
		}
		if (required)
		{
			if (!_failureTable.TryGetValue(id + "." + key, out var value4))
			{
				value4 = "<" + id + "." + key + ">";
				_failureTable.Add(id + "." + key, value4);
				Debug.LogError("[Localization:" + typeof(T).Name + "] " + id + "." + key + " not found");
			}
			return value4;
		}
		return null;
	}

	internal static IReadOnlyList<string> LocalizeListProperty(string id, string key, bool required)
	{
		if (_typeLocalizers.TryGetValue(id, out var value) && value.TryGetValue(key, out var value2))
		{
			if (value2 is IReadOnlyList<string> result)
			{
				return result;
			}
			if (!_failureTable.TryGetValue(id + "." + key, out var value3))
			{
				value3 = "<Error>";
				_failureTable.Add(id + "." + key, value3);
				Debug.LogError("[Localization:" + typeof(T).Name + "] " + id + "." + key + " (" + value2.GetType().Name + ") is not list of string");
			}
			return FaultTolerantArray<string>.Empty(value3, "[Localization:" + typeof(T).Name + "] " + id + "." + key + " type error.");
		}
		if (required)
		{
			if (!_failureTable.TryGetValue(id + "." + key, out var value4))
			{
				value4 = "<Null>";
				_failureTable.Add(id + "." + key, value4);
				Debug.LogError("[Localization:" + typeof(T).Name + "] " + id + "." + key + " not found");
			}
			return FaultTolerantArray<string>.Empty("<null>", "[Localization:" + typeof(T).Name + "] " + id + "." + key + " not found.");
		}
		return null;
	}

	public static Type TryGetType(string id)
	{
		if (TypeDict.TryGetValue(id, out var value) || FullNameTypeDict.TryGetValue(id, out value))
		{
			return value;
		}
		return null;
	}

	public static Type GetType(string id)
	{
		return TryGetType(id) ?? throw new ArgumentException("Cannot find " + typeof(T).Name + " type '" + id + "'");
	}

	public static T TryCreateInstance(string id)
	{
		Type type = TryGetType(id);
		if (!(type == null))
		{
			return InternalCreateInstance(type);
		}
		return null;
	}

	public static T CreateInstance(string id)
	{
		T val = TryCreateInstance(id);
		if (val != null)
		{
			return val;
		}
		throw new ArgumentException("Cannot create instance " + id + " of type " + typeof(T).Name);
	}

	public static T TryCreateInstance(Type type)
	{
		if (!type.IsSubclassOf(typeof(T)))
		{
			throw new ArgumentException("Type " + type.Name + " is not sub-class of " + typeof(T).Name);
		}
		return InternalCreateInstance(type);
	}

	public static T CreateInstance(Type type)
	{
		if (!type.IsSubclassOf(typeof(T)))
		{
			throw new ArgumentException("Type " + type.Name + " is not sub-class of " + typeof(T).Name);
		}
		T val = TryCreateInstance(type);
		if (val != null)
		{
			return val;
		}
		throw new ArgumentException("Cannot create instance " + type.Name + " of type " + typeof(T).Name);
	}

	public static TDerived TryCreateInstance<TDerived>() where TDerived : T
	{
		return (TDerived)TryCreateInstance(typeof(TDerived));
	}

	public static TDerived CreateInstance<TDerived>() where TDerived : T
	{
		return (TDerived)CreateInstance(typeof(TDerived));
	}
}
