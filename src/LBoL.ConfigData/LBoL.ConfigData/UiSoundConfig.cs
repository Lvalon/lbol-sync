using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class UiSoundConfig
{
	private static UiSoundConfig[] _data = Array.Empty<UiSoundConfig>();

	private static Dictionary<string, UiSoundConfig> _NameTable = _data.ToDictionary((UiSoundConfig elem) => elem.Name);

	public string Name { get; private set; }

	public string Folder { get; private set; }

	public string Path { get; private set; }

	public float Volume { get; private set; }

	private UiSoundConfig(string Name, string Folder, string Path, float Volume)
	{
		this.Name = Name;
		this.Folder = Folder;
		this.Path = Path;
		this.Volume = Volume;
	}

	public static IReadOnlyList<UiSoundConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static UiSoundConfig FromName(string Name)
	{
		ConfigDataManager.Initialize();
		UiSoundConfig value;
		return (!_NameTable.TryGetValue(Name, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{UiSoundConfig Name=" + ConfigDataManager.System_String.ToString(Name) + ", Folder=" + ConfigDataManager.System_String.ToString(Folder) + ", Path=" + ConfigDataManager.System_String.ToString(Path) + ", Volume=" + ConfigDataManager.System_Single.ToString(Volume) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		UiSoundConfig[] array = new UiSoundConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new UiSoundConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader));
		}
		_data = array;
		_NameTable = _data.ToDictionary((UiSoundConfig elem) => elem.Name);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/UiSoundConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load UiSoundConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'UiSoundConfig', please reimport config data");
		}
	}
}
