using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security.Cryptography;
using System.Text;
using Cysharp.Threading.Tasks;
using LBoL.Core.Helpers;
using UnityEngine;
using YamlDotNet.Helpers;
using YamlDotNet.RepresentationModel;
using YamlDotNet.Serialization;

namespace LBoL.Core;

public static class Localization
{
	internal delegate string PluralRuleGetter(int n);

	private delegate string Humanizer(string input);

	private static readonly Dictionary<string, object> LocalizationTable = new Dictionary<string, object>();

	private static readonly Dictionary<string, string> FailureTable = new Dictionary<string, string>();

	public static Locale CurrentLocale { get; private set; } = Locale.ZhHans;

	internal static PluralRuleGetter CardinalRule { get; private set; } = FallbackRule;

	internal static PluralRuleGetter OrdinalRule { get; private set; } = FallbackRule;

	private static Humanizer CurrentHumanizer { get; set; }

	private static PluralRuleGetter GetCardinalHandler(Locale locale)
	{
		return locale switch
		{
			Locale.En => (PluralRuleGetter)OneOtherCardinalRule, 
			Locale.ZhHans => OneOtherCardinalRule, 
			Locale.ZhHant => OneOtherCardinalRule, 
			Locale.Ja => FallbackRule, 
			Locale.Ru => RussianCardinalRule, 
			Locale.Es => OneOtherCardinalRule, 
			Locale.Pl => PolishUkrainianCardinalRule, 
			Locale.Pt => FrenchPortugueseCardinalRule, 
			Locale.Fr => FrenchPortugueseCardinalRule, 
			Locale.Tr => OneOtherCardinalRule, 
			Locale.Ko => FallbackRule, 
			Locale.Vi => FallbackRule, 
			Locale.It => FallbackRule, 
			Locale.De => OneOtherCardinalRule, 
			Locale.Uk => PolishUkrainianCardinalRule, 
			Locale.Hu => FallbackRule, 
			Locale.Celtic => OneOtherCardinalRule, 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
	}

	private static PluralRuleGetter GetOrdinalHandler(Locale locale)
	{
		return locale switch
		{
			Locale.En => (PluralRuleGetter)EnglishOrdinalRule, 
			Locale.ZhHans => FallbackRule, 
			Locale.ZhHant => FallbackRule, 
			Locale.Ja => FallbackRule, 
			Locale.Ru => FallbackRule, 
			Locale.Es => FallbackRule, 
			Locale.Pl => FallbackRule, 
			Locale.Pt => FallbackRule, 
			Locale.Fr => OneOtherCardinalRule, 
			Locale.Tr => FallbackRule, 
			Locale.Ko => FallbackRule, 
			Locale.Vi => FallbackRule, 
			Locale.It => FallbackRule, 
			Locale.De => FallbackRule, 
			Locale.Uk => FallbackRule, 
			Locale.Hu => FallbackRule, 
			Locale.Celtic => EnglishOrdinalRule, 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
	}

	private static string FallbackRule(int n)
	{
		return null;
	}

	private static string OneOtherCardinalRule(int n)
	{
		if (n != 1)
		{
			return null;
		}
		return "one";
	}

	private static string EnglishOrdinalRule(int n)
	{
		int num = n % 10;
		int num2 = n % 100;
		if (num == 1 && num2 != 11)
		{
			return "one";
		}
		if (num == 2 && num2 != 12)
		{
			return "two";
		}
		if (num == 3 && num2 != 13)
		{
			return "few";
		}
		return null;
	}

	private static string RussianCardinalRule(int n)
	{
		int num = n % 10;
		int num2 = n % 100;
		if (num == 1 && num2 != 11)
		{
			return "one";
		}
		if (num >= 2 && num <= 4 && (num2 < 12 || num2 > 14))
		{
			return "few";
		}
		return "many";
	}

	private static string PolishUkrainianCardinalRule(int n)
	{
		if (n == 1)
		{
			return "one";
		}
		int num = n % 10;
		int num2 = n % 100;
		if (num >= 2 && num <= 4 && (num2 < 12 || num2 > 14))
		{
			return "few";
		}
		return "many";
	}

	private static string FrenchPortugueseCardinalRule(int n)
	{
		if (n <= 1)
		{
			return "one";
		}
		if (n % 1000000 == 0)
		{
			return "many";
		}
		return null;
	}

	public static void TestCardinal(Locale locale, string one, string few, string many, string other)
	{
		StringBuilder stringBuilder = new StringBuilder();
		PluralRuleGetter handler = GetCardinalHandler(locale);
		stringBuilder.AppendLine(Get(0));
		for (int i = 1; i <= 50; i++)
		{
			for (int j = 0; j < 3; j++)
			{
				stringBuilder.Append(Get(i + 50 * j).PadRight(16));
			}
			stringBuilder.AppendLine();
		}
		string text = stringBuilder.ToString();
		string text2 = string.Concat(from n in SHA256.Create().ComputeHash(new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetBytes(text))
			select n.ToString("x2"));
		Debug.Log(text + "\n\nHash: " + text2);
		string Get(int n)
		{
			string text3 = handler(n);
			string text4 = n.ToString().PadLeft(2);
			return text4 + " " + ((text3 switch
			{
				null => other, 
				"one" => one ?? other, 
				"few" => few ?? other, 
				"many" => many ?? other, 
				_ => throw new ArgumentOutOfRangeException(), 
			}) ?? ("<" + text3 + ">"));
		}
	}

	private static Humanizer GetHumanizer(Locale locale)
	{
		switch (locale)
		{
		case Locale.En:
		case Locale.Ru:
		case Locale.Es:
		case Locale.Pl:
		case Locale.Pt:
		case Locale.Tr:
		case Locale.Celtic:
			return UppercaseFirstLetter;
		default:
			return Identity;
		}
	}

	private static string Identity(string input)
	{
		return input;
	}

	private static string UppercaseFirstLetter(string input)
	{
		if (input.Length > 0 && char.IsLower(input[0]))
		{
			return char.ToUpper(input[0]) + input.Substring(1, input.Length - 1);
		}
		return input;
	}

	public static string Humanize(string input)
	{
		return CurrentHumanizer?.Invoke(input) ?? input;
	}

	public static void SetCurrentLocale(Locale locale)
	{
		CurrentLocale = locale;
		CardinalRule = GetCardinalHandler(locale);
		OrdinalRule = GetOrdinalHandler(locale);
		CurrentHumanizer = GetHumanizer(locale);
	}

	private static YamlMappingNode ParseYaml(string content)
	{
		using StringReader input = new StringReader(content);
		YamlStream yamlStream = new YamlStream();
		yamlStream.Load(input);
		return (yamlStream.Documents.Count > 0) ? ((YamlMappingNode)yamlStream.Documents[0].RootNode) : new YamlMappingNode();
	}

	private static string GetFileLocaleTag()
	{
		if (CurrentLocale != Locale.Celtic)
		{
			return CurrentLocale.ToTag();
		}
		return "en";
	}

	private static async UniTask<string> ReadFileAsync(string name, bool logError = true)
	{
		string path = Path.Combine("Localization", GetFileLocaleTag(), name + ".yaml");
		try
		{
			return await StreamingAssetsHelper.ReadAllTextAsync(path);
		}
		catch (Exception arg)
		{
			if (logError)
			{
				Debug.LogError($"[Localization] Loading {path} failed: {arg}");
			}
			return string.Empty;
		}
	}

	internal static async UniTask<YamlMappingNode> LoadFileAsync(string name, bool logError = true)
	{
		string content = await ReadFileAsync(name, logError);
		return await UniTask.RunOnThreadPool(() => ParseYaml(content));
	}

	private static void DefaultSetter(PropertyInfo prop, object obj)
	{
		if (prop.PropertyType == typeof(string))
		{
			prop.SetValue(obj, "<" + obj.GetType().Name + "." + prop.Name + ">");
		}
	}

	private static Dictionary<string, object> CreatePropertyLocalizeTable(string id, YamlMappingNode mapping)
	{
		Dictionary<string, object> dictionary = new Dictionary<string, object>();
		foreach (var (yamlNode3, yamlNode4) in mapping)
		{
			if (!(yamlNode3 is YamlScalarNode yamlScalarNode))
			{
				Debug.LogError($"[Localization] Key {yamlNode3} is not scalar");
			}
			else if (yamlNode4 is YamlScalarNode yamlScalarNode2)
			{
				if (!dictionary.TryAdd(yamlScalarNode.Value, yamlScalarNode2.Value))
				{
					Debug.LogError($"[Localization] Cannot set {yamlScalarNode} to {yamlScalarNode2}");
				}
			}
			else if (yamlNode4 is YamlSequenceNode yamlSequenceNode)
			{
				List<string> list = new List<string>();
				foreach (YamlNode item in yamlSequenceNode)
				{
					if (!(item is YamlScalarNode yamlScalarNode3))
					{
						Debug.LogError($"[Localization] Elem {item} is not scalar");
						list.Add("<Error>");
					}
					else
					{
						list.Add(yamlScalarNode3.Value);
					}
				}
				if (!dictionary.TryAdd(yamlScalarNode.Value, list.ToArray()))
				{
					Debug.LogError($"[Localization] Cannot set {yamlScalarNode} to {yamlSequenceNode}");
				}
			}
			else
			{
				Debug.LogError($"[Localization] Value {yamlNode4} is not scalar or sequence");
			}
		}
		return dictionary;
	}

	internal static async UniTask<Dictionary<string, Dictionary<string, object>>> LoadTypeLocalizationTableAsync(Type baseType, IEnumerable<Type> subTypes)
	{
		YamlMappingNode content = await LoadFileAsync(baseType.Name);
		return await UniTask.RunOnThreadPool(() => InternalLoadTypeLocalizationTable(content, baseType, subTypes));
	}

	private static Dictionary<string, Dictionary<string, object>> InternalLoadTypeLocalizationTable(YamlMappingNode documentRoot, Type baseType, IEnumerable<Type> subTypes)
	{
		Dictionary<string, Dictionary<string, object>> dictionary = new Dictionary<string, Dictionary<string, object>>();
		try
		{
			IOrderedDictionary<YamlNode, YamlNode> children = documentRoot.Children;
			foreach (Type subType in subTypes)
			{
				string name = subType.Name;
				try
				{
					if (children.TryGetValue(name, out var value) && value is YamlMappingNode mapping)
					{
						dictionary.Add(name, CreatePropertyLocalizeTable(subType.Name, mapping));
					}
					else
					{
						dictionary.Add(name, new Dictionary<string, object>());
					}
				}
				catch (Exception ex)
				{
					Debug.LogError("Adding localizer for '" + name + "' (" + baseType.Name + ") failed: " + ex.Message);
					dictionary.Add(name, new Dictionary<string, object>());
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
				Debug.LogError("[Localization] " + key + " not found");
				value2 = "<" + key + ">";
				FailureTable.Add(key, value2);
			}
			return value2;
		}
		if (!(value is string text))
		{
			if (!FailureTable.TryGetValue(key, out var value3))
			{
				Debug.LogError("[Localization] " + key + " is not string");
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
			Debug.LogError("[Localization] " + key + " decorating failed: " + ex.Message);
			return "<" + key + " (error)>";
		}
	}

	public static string TryLocalize(string key, bool decorate = true)
	{
		if (!LocalizationTable.TryGetValue(key, out var value) || !(value is string text))
		{
			return null;
		}
		try
		{
			return decorate ? StringDecorator.Decorate(text) : text;
		}
		catch
		{
			return null;
		}
	}

	public static string LocalizeFormat(string key, params object[] args)
	{
		if (!LocalizationTable.TryGetValue(key, out var value))
		{
			if (!FailureTable.TryGetValue(key, out var value2))
			{
				Debug.LogError("[Localization] " + key + " not found");
				value2 = "<" + key + ">";
				FailureTable.Add(key, value2);
			}
			return value2;
		}
		if (!(value is string format))
		{
			if (!FailureTable.TryGetValue(key, out var value3))
			{
				Debug.LogError("[Localization] " + key + " is not string");
				value3 = "<" + key + ">";
				FailureTable.Add(key, value3);
			}
			return value3;
		}
		string source;
		try
		{
			source = format.SequenceFormat(args);
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] " + key + " formating failed: " + ex.Message);
			return "<" + key + " (error)>";
		}
		try
		{
			return StringDecorator.Decorate(source);
		}
		catch (Exception ex2)
		{
			Debug.LogError("[Localization] " + key + " decorating failed: " + ex2.Message);
			return "<" + key + " (error)>";
		}
	}

	public static IList<string> LocalizeStrings(string key, bool decorate = true)
	{
		if (!LocalizationTable.TryGetValue(key, out var value))
		{
			Debug.LogError("[Localization] " + key + " not found");
			return new FaultTolerantArray<string>(Array.Empty<string>(), "<null>", "[Localization] <" + key + "> not found");
		}
		if (!(value is string[] array))
		{
			Debug.LogError("[Localization] " + key + " is not array of strings");
			return new FaultTolerantArray<string>(Array.Empty<string>(), "<null>", "[Localization] <" + key + "> is not array of string");
		}
		if (!decorate)
		{
			return new FaultTolerantArray<string>(Enumerable.Select(array, StringDecorator.Decorate), "<null>", "[Localization] <" + key + ">[{0}] not found");
		}
		return new FaultTolerantArray<string>(array, "<null>", "[Localization] <" + key + ">[{0}] not found");
	}

	public static async UniTask ReloadCommonAsync()
	{
		LocalizationTable.Clear();
		FailureTable.Clear();
		await LoadTableAsync("Common");
		await LoadTableAsync("Bgm");
	}

	public static async UniTask<Dictionary<string, T>> LoadFileAsync<T>(string name)
	{
		Deserializer deserializer = new Deserializer();
		Deserializer deserializer2 = deserializer;
		return deserializer2.Deserialize<Dictionary<string, T>>(await ReadFileAsync(name)) ?? new Dictionary<string, T>();
	}
}
