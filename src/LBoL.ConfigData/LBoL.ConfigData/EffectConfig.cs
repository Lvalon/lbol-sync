using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class EffectConfig
{
	private static EffectConfig[] _data = Array.Empty<EffectConfig>();

	private static Dictionary<string, EffectConfig> _NameTable = _data.ToDictionary((EffectConfig elem) => elem.Name);

	public string Name { get; private set; }

	public string Path { get; private set; }

	public float Life { get; private set; }

	public int LoadingPriority { get; private set; }

	private EffectConfig(string Name, string Path, float Life, int LoadingPriority)
	{
		this.Name = Name;
		this.Path = Path;
		this.Life = Life;
		this.LoadingPriority = LoadingPriority;
	}

	public static IReadOnlyList<EffectConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static EffectConfig FromName(string Name)
	{
		ConfigDataManager.Initialize();
		EffectConfig value;
		return (!_NameTable.TryGetValue(Name, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{EffectConfig Name=" + ConfigDataManager.System_String.ToString(Name) + ", Path=" + ConfigDataManager.System_String.ToString(Path) + ", Life=" + ConfigDataManager.System_Single.ToString(Life) + ", LoadingPriority=" + ConfigDataManager.System_Int32.ToString(LoadingPriority) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		EffectConfig[] array = new EffectConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new EffectConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader));
		}
		_data = array;
		_NameTable = _data.ToDictionary((EffectConfig elem) => elem.Name);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/EffectConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load EffectConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'EffectConfig', please reimport config data");
		}
	}
}
