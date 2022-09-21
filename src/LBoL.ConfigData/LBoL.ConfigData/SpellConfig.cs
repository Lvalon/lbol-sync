using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class SpellConfig
{
	private static SpellConfig[] _data = Array.Empty<SpellConfig>();

	private static Dictionary<string, SpellConfig> _NameTable = _data.ToDictionary((SpellConfig elem) => elem.Name);

	public string Title { get; private set; }

	public string Name { get; private set; }

	public string Resource { get; private set; }

	private SpellConfig(string Title, string Name, string Resource)
	{
		this.Title = Title;
		this.Name = Name;
		this.Resource = Resource;
	}

	public static IReadOnlyList<SpellConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static SpellConfig FromName(string Name)
	{
		ConfigDataManager.Initialize();
		SpellConfig value;
		return (!_NameTable.TryGetValue(Name, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{SpellConfig Title=" + ConfigDataManager.System_String.ToString(Title) + ", Name=" + ConfigDataManager.System_String.ToString(Name) + ", Resource=" + ConfigDataManager.System_String.ToString(Resource) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		SpellConfig[] array = new SpellConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new SpellConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader));
		}
		_data = array;
		_NameTable = _data.ToDictionary((SpellConfig elem) => elem.Name);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/SpellConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load SpellConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'SpellConfig', please reimport config data");
		}
	}
}
