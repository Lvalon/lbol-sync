using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using LBoL.Base;
using LBoL.Core.Helpers;
using UnityEngine;
using YamlDotNet.RepresentationModel;

namespace LBoL.Core;

public static class Keywords
{
	private static readonly List<Keyword> AllKeywords = (from k in EnumHelper<Keyword>.GetValues()
		where k != Keyword.None
		select k).ToList();

	private static readonly Dictionary<Keyword, KeywordDisplayWord> KeywordTable = new Dictionary<Keyword, KeywordDisplayWord>();

	public static async UniTask ReloadAsync()
	{
		KeywordTable.Clear();
		YamlMappingNode yamlMappingNode;
		try
		{
			yamlMappingNode = await Localization.LoadFileAsync("Keyword");
		}
		catch (Exception ex)
		{
			Debug.LogError("Faild to localize keywords: " + ex.Message);
			yamlMappingNode = new YamlMappingNode();
		}
		foreach (Keyword allKeyword in AllKeywords)
		{
			string text = EnumHelper<Keyword>.GetName(allKeyword);
			string source = "<" + text + ".Description>";
			if (yamlMappingNode.Children.TryGetValue(text, out YamlNode value))
			{
				if (value is YamlMappingNode yamlMappingNode2)
				{
					if (yamlMappingNode2.Children.TryGetValue("Name", out YamlNode value2) && value2 is YamlScalarNode yamlScalarNode)
					{
						text = yamlScalarNode.Value;
					}
					if (yamlMappingNode2.Children.TryGetValue("Description", out YamlNode value3) && value3 is YamlScalarNode yamlScalarNode2)
					{
						source = yamlScalarNode2.Value;
					}
				}
				else
				{
					Debug.LogError("[Localization] Keyword for <" + text + "> is not table");
				}
			}
			else
			{
				Debug.LogError("[Localization] Keyword not found for <" + text + ">");
			}
			KeywordAttribute customAttribute = typeof(Keyword).GetMember(allKeyword.ToString()).First().GetCustomAttribute<KeywordAttribute>();
			bool isAutoAppend = customAttribute?.AutoAppend ?? true;
			bool isVerbose = customAttribute?.IsVerbose ?? false;
			bool isHidden = customAttribute?.Hidden ?? false;
			KeywordTable.Add(allKeyword, new KeywordDisplayWord(allKeyword, text, StringDecorator.Decorate(source), isAutoAppend, isVerbose, isHidden));
		}
	}

	public static IEnumerable<Keyword> EnumerateComponents(Keyword keyword)
	{
		return AllKeywords.Where((Keyword c) => keyword.HasFlag(c));
	}

	public static KeywordDisplayWord GetDisplayWord(Keyword keyword)
	{
		if (KeywordTable.TryGetValue(keyword, out var value))
		{
			return value;
		}
		Debug.LogError($"Cannot get keyword display word for '{keyword}'");
		return null;
	}
}
