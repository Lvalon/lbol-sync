using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using UnityEngine;
using YamlDotNet.RepresentationModel;

namespace LBoL.Core;

public static class EntityNameTable
{
	private static Dictionary<string, string> _extraTable;

	public static async UniTask ReloadExtraLocalizationAsync()
	{
		try
		{
			_extraTable = new Dictionary<string, string>();
			foreach (var (yamlNode3, yamlNode4) in (await Localization.LoadFileAsync("ExtraName", logError: false)).Children)
			{
				if (!(yamlNode3 is YamlScalarNode yamlScalarNode))
				{
					Debug.LogError($"[Localization] ExtraName key {yamlNode3} is not scalar");
					continue;
				}
				string value = yamlScalarNode.Value;
				if (!(yamlNode4 is YamlScalarNode yamlScalarNode2))
				{
					Debug.LogError($"[Localization] ExtraName value of {value} is not scalar: {yamlNode4}");
				}
				else if (!_extraTable.TryAdd(value, yamlScalarNode2.Value))
				{
					Debug.LogError("[Localization] Cannot add duplicated " + value + " to ExtraName");
				}
			}
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] failed to load ExtraName.yaml: " + ex.Message);
			_extraTable = null;
		}
	}

	internal static string TryGetExhibit(string id, string @case)
	{
		if (_extraTable != null && _extraTable.TryGetValue("Exhibit." + id + ":" + @case, out var value))
		{
			return value;
		}
		return null;
	}

	internal static string TryGetCard(string id, string @case)
	{
		if (_extraTable != null && _extraTable.TryGetValue("Card." + id + ":" + @case, out var value))
		{
			return value;
		}
		return null;
	}
}
