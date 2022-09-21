using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class SfxConfig
{
	private static SfxConfig[] _data = Array.Empty<SfxConfig>();

	private static Dictionary<string, SfxConfig> _NameTable = _data.ToDictionary((SfxConfig elem) => elem.Name);

	public string Name { get; private set; }

	public string Folder { get; private set; }

	public string Path { get; private set; }

	public double Rep { get; private set; }

	public float Volume { get; private set; }

	private SfxConfig(string Name, string Folder, string Path, double Rep, float Volume)
	{
		this.Name = Name;
		this.Folder = Folder;
		this.Path = Path;
		this.Rep = Rep;
		this.Volume = Volume;
	}

	public static IReadOnlyList<SfxConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static SfxConfig FromName(string Name)
	{
		ConfigDataManager.Initialize();
		SfxConfig value;
		return (!_NameTable.TryGetValue(Name, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{SfxConfig Name=" + ConfigDataManager.System_String.ToString(Name) + ", Folder=" + ConfigDataManager.System_String.ToString(Folder) + ", Path=" + ConfigDataManager.System_String.ToString(Path) + ", Rep=" + ConfigDataManager.System_Double.ToString(Rep) + ", Volume=" + ConfigDataManager.System_Single.ToString(Volume) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		SfxConfig[] array = new SfxConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new SfxConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Double.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader));
		}
		_data = array;
		_NameTable = _data.ToDictionary((SfxConfig elem) => elem.Name);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/SfxConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load SfxConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'SfxConfig', please reimport config data");
		}
	}
}
