using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YamlDotNet.RepresentationModel;

namespace LBoL.Core;

public static class Achievements
{
	private sealed class AchievementDisplayWord : IDisplayWord, IEquatable<IDisplayWord>
	{
		private string Key { get; }

		public string Name { get; }

		public string Description { get; }

		public bool IsVerbose => false;

		public AchievementDisplayWord(string key, string name, string description)
		{
			Key = key;
			Name = name;
			Description = description;
		}

		public bool Equals(IDisplayWord other)
		{
			if (other is AchievementDisplayWord achievementDisplayWord)
			{
				return Key == achievementDisplayWord.Key;
			}
			return false;
		}
	}

	private static Dictionary<string, AchievementDisplayWord> _table = new Dictionary<string, AchievementDisplayWord>();

	public static async UniTask ReloadLocalizationAsync()
	{
		_table.Clear();
		try
		{
			foreach (var (yamlNode3, yamlNode4) in (await Localization.LoadFileAsync("Achievement")).Children)
			{
				if (!(yamlNode3 is YamlScalarNode yamlScalarNode))
				{
					Debug.LogError($"[Localization] Achievement key {yamlNode3} is not scalar");
					continue;
				}
				string value = yamlScalarNode.Value;
				if (!(yamlNode4 is YamlMappingNode { Children: var children }))
				{
					Debug.LogError($"[Localization] Achievement of {value} is not mapping: {yamlNode4}");
					continue;
				}
				string name;
				if (children.TryGetValue("Name", out YamlNode value2) && value2 is YamlScalarNode yamlScalarNode2)
				{
					name = yamlScalarNode2.Value;
				}
				else
				{
					Debug.LogWarning("[Localization] Achievement of " + value + " has no Name or Name is not scalar");
					name = "<" + value + ".Name>";
				}
				string description;
				if (children.TryGetValue("Description", out YamlNode value3) && value3 is YamlScalarNode yamlScalarNode3)
				{
					description = yamlScalarNode3.Value;
				}
				else
				{
					Debug.LogWarning("[Localization] Achievement of " + value + " has no Description or Description is not scalar");
					description = "<" + value + ".Description>";
				}
				if (!_table.TryAdd(value, new AchievementDisplayWord(value, name, description)))
				{
					Debug.LogError("[Localization] Cannot add duplicated " + value + " to UnitName");
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] failed to load Achievement.yaml: " + ex.Message);
		}
	}

	public static IDisplayWord GetAchievementDisplayWord(string key)
	{
		if (!_table.TryGetValue(key, out var value))
		{
			return new AchievementDisplayWord(key, "<" + key + ".Name>", "<" + key + ".Description>");
		}
		return new AchievementDisplayWord(key, value.Name, value.Description);
	}
}
