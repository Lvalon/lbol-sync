using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using LBoL.Base.Extensions;
using LBoL.Core.Attributes;
using LBoL.Core.Helpers;
using UnityEngine;
using YamlDotNet.Helpers;
using YamlDotNet.RepresentationModel;
using YamlDotNet.Serialization;

namespace LBoL.Core;

public static class Localization
{
	private class FaultTolerantArray<T> : IList<T>, ICollection<T>, IEnumerable<T>, IEnumerable
	{
		private readonly T[] _inner;

		private readonly T _defaultValue;

		private readonly string _errorFormatter;

		public int Count => _inner.Length;

		public bool IsReadOnly => true;

		public T this[int index]
		{
			get
			{
				if (index >= 0 && index < _inner.Length)
				{
					return _inner[index];
				}
				Debug.LogError(_errorFormatter);
				return _defaultValue;
			}
			set
			{
				throw new NotSupportedException();
			}
		}

		public FaultTolerantArray(IEnumerable<T> elem, T defaultValue, string errorFormatter)
		{
			_inner = elem.ToArray();
			_defaultValue = defaultValue;
			_errorFormatter = errorFormatter;
		}

		public IEnumerator<T> GetEnumerator()
		{
			return ((IEnumerable<T>)_inner).GetEnumerator();
		}

		IEnumerator IEnumerable.GetEnumerator()
		{
			return GetEnumerator();
		}

		public void Add(T item)
		{
			throw new NotSupportedException();
		}

		public void Clear()
		{
			throw new NotSupportedException();
		}

		public bool Contains(T item)
		{
			return _inner.Contains(item);
		}

		public void CopyTo(T[] array, int arrayIndex)
		{
			_inner.CopyTo(array, arrayIndex);
		}

		public bool Remove(T item)
		{
			throw new NotSupportedException();
		}

		public int IndexOf(T item)
		{
			return CollectionsExtensions.IndexOf(_inner, item);
		}

		public void Insert(int index, T item)
		{
			throw new NotSupportedException();
		}

		public void RemoveAt(int index)
		{
			throw new NotSupportedException();
		}
	}

	private static readonly Dictionary<string, object> LocalizationTable = new Dictionary<string, object>();

	private static readonly Dictionary<string, string> FailureTable = new Dictionary<string, string>();

	public static Locale CurrentLocale { get; private set; } = Locale.ZhHans;

	public static void SetCurrentLocale(Locale locale)
	{
		CurrentLocale = locale;
	}

	private static YamlMappingNode ParseYaml(string content)
	{
		using StringReader input = new StringReader(content);
		YamlStream yamlStream = new YamlStream();
		yamlStream.Load(input);
		return (yamlStream.Documents.Count > 0) ? ((YamlMappingNode)yamlStream.Documents[0].RootNode) : new YamlMappingNode();
	}

	private static async UniTask<string> ReadFileAsync(string name)
	{
		string path = Path.Combine("Localization", CurrentLocale.ToTag(), name + ".yaml");
		try
		{
			return await StreamingAssetsHelper.ReadAllTextAsync(path);
		}
		catch (Exception arg)
		{
			Debug.LogError($"Localization: Loading {path} failed: {arg}");
			return null;
		}
	}

	internal static async UniTask<YamlMappingNode> LoadFileAsync(string name)
	{
		string content = await ReadFileAsync(name);
		return await UniTask.RunOnThreadPool(() => ParseYaml(content));
	}

	private static void DefaultSetter(PropertyInfo prop, object obj)
	{
		if (prop.PropertyType == typeof(string))
		{
			prop.SetValue(obj, "<" + obj.GetType().Name + "." + prop.Name + ">");
		}
	}

	internal static async UniTask<Dictionary<string, PropertyMapper<LocalizePropertyAttribute>>> LoadTypeLocalizationTableAsync(Type baseType, IEnumerable<Type> subTypes)
	{
		YamlMappingNode content = await LoadFileAsync(baseType.Name);
		return await UniTask.RunOnThreadPool(() => InternalLoadTypeLocalizationTable(content, baseType, subTypes));
	}

	private static Dictionary<string, PropertyMapper<LocalizePropertyAttribute>> InternalLoadTypeLocalizationTable(YamlMappingNode documentRoot, Type baseType, IEnumerable<Type> subTypes)
	{
		Dictionary<string, PropertyMapper<LocalizePropertyAttribute>> dictionary = new Dictionary<string, PropertyMapper<LocalizePropertyAttribute>>();
		try
		{
			IOrderedDictionary<YamlNode, YamlNode> children = documentRoot.Children;
			foreach (Type subType in subTypes)
			{
				string name = subType.Name;
				try
				{
					if (children.TryGetValue(name, out var value) && value is YamlMappingNode table)
					{
						dictionary.Add(name, new PropertyMapper<LocalizePropertyAttribute>(subType, table, DefaultSetter));
					}
					else
					{
						dictionary.Add(name, PropertyMapper<LocalizePropertyAttribute>.Empty(subType, DefaultSetter));
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("Adding localizer for '" + name + "' (" + baseType.Name + ") failed: " + ex.Message);
					dictionary.Add(name, PropertyMapper<LocalizePropertyAttribute>.Empty(subType, DefaultSetter));
				}
			}
		}
		catch (Exception ex2)
		{
			Debug.LogError("Localization: Cannot register type '" + baseType.Name + "' (" + ex2.Message + ")");
		}
		return dictionary;
	}

	private static async UniTask LoadTableAsync(string fileName)
	{
		try
		{
			foreach (var (yamlNode3, yamlNode4) in (await LoadFileAsync(fileName)).Children)
			{
				if (!(yamlNode3 is YamlScalarNode yamlScalarNode))
				{
					Debug.LogError($"Localization: {fileName} contains non-scalar key: {yamlNode3}");
				}
				else if (!(yamlNode4 is YamlMappingNode mapping))
				{
					Debug.LogError($"Localization: {fileName} contains non-mapping key: {yamlNode3}: {yamlNode4}");
				}
				else
				{
					LoadInnerTable(yamlScalarNode.Value, mapping);
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("Localization: load '" + fileName + "' failed (" + ex.Message + ")");
		}
	}

	private static void LoadInnerTable(string prefix, YamlMappingNode mapping)
	{
		foreach (var (yamlNode3, yamlNode4) in mapping.Children)
		{
			if (!(yamlNode3 is YamlScalarNode yamlScalarNode))
			{
				Debug.LogError($"Non-scalar key: {yamlNode3}");
			}
			else if (yamlScalarNode.Value == null)
			{
				Debug.LogError("Empty key");
			}
			else if (yamlNode4 is YamlScalarNode yamlScalarNode2)
			{
				if (!LocalizationTable.TryAdd(prefix + "." + yamlScalarNode.Value, yamlScalarNode2.Value))
				{
					Debug.LogError($"Cannot add duplicated {prefix}.{yamlNode3} = {yamlScalarNode2}");
				}
			}
			else if (yamlNode4 is YamlSequenceNode yamlSequenceNode)
			{
				string[] array = new string[yamlSequenceNode.Children.Count];
				for (int i = 0; i < array.Length; i++)
				{
					if (!(yamlSequenceNode.Children[i] is YamlScalarNode yamlScalarNode3))
					{
						Debug.LogError($"{prefix}.{yamlNode3}[{i}] is not string");
						array[i] = "<null>";
					}
					else
					{
						array[i] = yamlScalarNode3.Value;
					}
				}
				if (!LocalizationTable.TryAdd(prefix + "." + yamlScalarNode.Value, array))
				{
					Debug.LogError($"Cannot add duplicated {prefix}.{yamlNode3}({array.Length})");
				}
			}
			else if (yamlNode4 is YamlMappingNode mapping2)
			{
				LoadInnerTable(prefix + "." + yamlScalarNode.Value, mapping2);
			}
			else
			{
				Debug.LogError($"Unknown type {prefix}.{yamlNode3} = {yamlNode4}");
			}
		}
	}

	public static string Localize(string key, bool decorate = true)
	{
		if (!LocalizationTable.TryGetValue(key, out var value))
		{
			if (!FailureTable.TryGetValue(key, out var value2))
			{
				Debug.LogError("[Localization] '" + key + "' not found");
				value2 = "<" + key + ">";
				FailureTable.Add(key, value2);
			}
			return value2;
		}
		if (!(value is string text))
		{
			if (!FailureTable.TryGetValue(key, out var value3))
			{
				Debug.LogError("[Localization] '" + key + "' is not string");
				value3 = "<" + key + ">";
				FailureTable.Add(key, value3);
			}
			return value3;
		}
		try
		{
			return decorate ? StringDecorator.Decorate(text) : text;
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] '" + key + "' decorating failed: " + ex.Message);
			return "<" + key + " (error)>";
		}
	}

	public static string LocalizeFormat(string key, params object[] args)
	{
		if (!LocalizationTable.TryGetValue(key, out var value))
		{
			if (!FailureTable.TryGetValue(key, out var value2))
			{
				Debug.LogError("[Localization] '" + key + "' not found");
				value2 = "<" + key + ">";
				FailureTable.Add(key, value2);
			}
			return value2;
		}
		if (!(value is string source))
		{
			if (!FailureTable.TryGetValue(key, out var value3))
			{
				Debug.LogError("[Localization] '" + key + "' is not string");
				value3 = "<" + key + ">";
				FailureTable.Add(key, value3);
			}
			return value3;
		}
		string format;
		try
		{
			format = StringDecorator.Decorate(source);
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] '" + key + "' decorating failed: " + ex.Message);
			return "<" + key + " (error)>";
		}
		try
		{
			return string.Format(format, args);
		}
		catch (Exception ex2)
		{
			Debug.LogError("[Localization] '" + key + "' formating failed: " + ex2.Message);
			return "<" + key + " (error)>";
		}
	}

	public static IList<string> LocalizeStrings(string key, bool decorate = true)
	{
		if (!LocalizationTable.TryGetValue(key, out var value))
		{
			Debug.LogError(key + " not found");
			return new FaultTolerantArray<string>(Array.Empty<string>(), "<null>", "Localization <" + key + "> not found");
		}
		if (!(value is string[] array))
		{
			Debug.LogError(key + " is not array of strings");
			return new FaultTolerantArray<string>(Array.Empty<string>(), "<null>", "Localization <" + key + "> is not array of string");
		}
		if (!decorate)
		{
			return new FaultTolerantArray<string>(array.Select(StringDecorator.Decorate), "<null>", "Localization <" + key + ">[{0}] not found");
		}
		return new FaultTolerantArray<string>(array, "<null>", "Localization <" + key + ">[{0}] not found");
	}

	public static async UniTask ReloadOthersAsync()
	{
		LocalizationTable.Clear();
		FailureTable.Clear();
		await LoadTableAsync("Common");
	}

	public static async UniTask<Dictionary<string, T>> LoadFileAsync<T>(string name)
	{
		Deserializer deserializer = new Deserializer();
		Deserializer deserializer2 = deserializer;
		return deserializer2.Deserialize<Dictionary<string, T>>(await ReadFileAsync(name)) ?? new Dictionary<string, T>();
	}
}
