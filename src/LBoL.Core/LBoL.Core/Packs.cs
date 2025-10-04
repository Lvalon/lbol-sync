using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YamlDotNet.RepresentationModel;

namespace LBoL.Core;

public static class Packs
{
	private sealed class PackDisplayWord : IDisplayWord, IEquatable<IDisplayWord>
	{
		private string Key { get; }

		public string Name { get; }

		public string Description { get; }

		public bool IsVerbose => false;

		public PackDisplayWord(string key, string name, string description)
		{
			Key = key;
			Name = name;
			Description = description;
		}

		public bool Equals(IDisplayWord other)
		{
			if (other is PackDisplayWord packDisplayWord)
			{
				return Key == packDisplayWord.Key;
			}
			return false;
		}
	}

	private static Dictionary<string, PackDisplayWord> _table = new Dictionary<string, PackDisplayWord>();

	public static async UniTask ReloadLocalizationAsync()
	{
		_table.Clear();
		try
		{
			foreach (var (yamlNode3, yamlNode4) in (await Localization.LoadFileAsync("Pack")).Children)
			{
				if (!(yamlNode3 is YamlScalarNode yamlScalarNode))
				{
					Debug.LogError($"[Localization] Pack key {yamlNode3} is not scalar");
					continue;
				}
				string value = yamlScalarNode.Value;
				if (!(yamlNode4 is YamlMappingNode { Children: var children }))
				{
					Debug.LogError($"[Localization] Pack of {value} is not mapping: {yamlNode4}");
					continue;
				}
				string name;
				if (children.TryGetValue("Name", out YamlNode value2) && value2 is YamlScalarNode yamlScalarNode2)
				{
					name = yamlScalarNode2.Value;
				}
				else
				{
					Debug.LogWarning("[Localization] Pack of " + value + " has no Name or Name is not scalar");
					name = "<" + value + ".Name>";
				}
				string description;
				if (children.TryGetValue("Description", out YamlNode value3) && value3 is YamlScalarNode yamlScalarNode3)
				{
					description = yamlScalarNode3.Value;
				}
				else
				{
					Debug.LogWarning("[Localization] Pack of " + value + " has no Description or Description is not scalar");
					description = "<" + value + ".Description>";
				}
				if (!_table.TryAdd(value, new PackDisplayWord(value, name, description)))
				{
					Debug.LogError("[Localization] Cannot add duplicated " + value + " to UnitName");
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] failed to load Pack.yaml: " + ex.Message);
		}
	}

	public static IDisplayWord GetPackDisplayWord(string key)
	{
		if (!_table.TryGetValue(key, out var value))
		{
			return new PackDisplayWord(key, "<" + key + ".Name>", "<" + key + ".Description>");
		}
		return new PackDisplayWord(key, value.Name, value.Description);
	}
}
