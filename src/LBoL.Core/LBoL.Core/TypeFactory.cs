using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using LBoL.Core.Attributes;
using LBoL.Core.Helpers;

namespace LBoL.Core;

internal static class TypeFactory<T> where T : class
{
	private static readonly bool IsLocalizable = typeof(T).IsDefined(typeof(LocalizableAttribute));

	private static readonly Dictionary<string, Type> FullNameTypeDict = new Dictionary<string, Type>();

	private static readonly Dictionary<string, Type> TypeDict = new Dictionary<string, Type>();

	private static Dictionary<string, PropertyMapper<LocalizePropertyAttribute>> _typeLocalizers;

	public static IEnumerable<Type> AllTypes => TypeDict.Values;

	internal static void Localize(T obj)
	{
		if (_typeLocalizers.TryGetValue(obj.GetType().Name, out var value))
		{
			value.SetProperties(obj);
		}
	}

	private static T InternalCreateInstance(Type type)
	{
		T val = (T)Activator.CreateInstance(type);
		if (IsLocalizable)
		{
			Localize(val);
		}
		(val as IInitializable)?.Initialize();
		(val as IVerifiable)?.Verify();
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
		_typeLocalizers = await Localization.LoadTypeLocalizationTableAsync(typeof(T), AllTypes);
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
