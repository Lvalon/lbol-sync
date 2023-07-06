using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class SpineEventConfig
{
	private static SpineEventConfig[] _data = Array.Empty<SpineEventConfig>();

	private static Dictionary<string, SpineEventConfig> _NameTable = _data.ToDictionary((SpineEventConfig elem) => elem.Name);

	public string Name { get; private set; }

	public string Sfx { get; private set; }

	public string Effect { get; private set; }

	private SpineEventConfig(string Name, string Sfx, string Effect)
	{
		this.Name = Name;
		this.Sfx = Sfx;
		this.Effect = Effect;
	}

	public static IReadOnlyList<SpineEventConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static SpineEventConfig FromName(string Name)
	{
		ConfigDataManager.Initialize();
		SpineEventConfig value;
		return (!_NameTable.TryGetValue(Name, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{SpineEventConfig Name=" + ConfigDataManager.System_String.ToString(Name) + ", Sfx=" + ConfigDataManager.System_String.ToString(Sfx) + ", Effect=" + ConfigDataManager.System_String.ToString(Effect) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		SpineEventConfig[] array = new SpineEventConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new SpineEventConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader));
		}
		_data = array;
		_NameTable = _data.ToDictionary((SpineEventConfig elem) => elem.Name);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/SpineEventConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load SpineEventConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'SpineEventConfig', please reimport config data");
		}
	}
}
