using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class IllustratorConfig
{
	private static IllustratorConfig[] _data = Array.Empty<IllustratorConfig>();

	private static Dictionary<string, IllustratorConfig> _IdTable = _data.ToDictionary((IllustratorConfig elem) => elem.Id);

	public string Id { get; private set; }

	public string Name { get; private set; }

	private IllustratorConfig(string Id, string Name)
	{
		this.Id = Id;
		this.Name = Name;
	}

	public static IReadOnlyList<IllustratorConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static IllustratorConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		IllustratorConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{IllustratorConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", Name=" + ConfigDataManager.System_String.ToString(Name) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		IllustratorConfig[] array = new IllustratorConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new IllustratorConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((IllustratorConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/IllustratorConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load IllustratorConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'IllustratorConfig', please reimport config data");
		}
	}
}
