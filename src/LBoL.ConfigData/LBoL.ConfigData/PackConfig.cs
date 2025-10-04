using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class PackConfig
{
	private static PackConfig[] _data = Array.Empty<PackConfig>();

	private static Dictionary<string, PackConfig> _IdTable = _data.ToDictionary((PackConfig elem) => elem.Id);

	public string Id { get; private set; }

	public IReadOnlyList<string> CardList { get; private set; }

	private PackConfig(string Id, IReadOnlyList<string> CardList)
	{
		this.Id = Id;
		this.CardList = CardList;
	}

	public static IReadOnlyList<PackConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static PackConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		PackConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{PackConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", CardList=[" + string.Join(", ", CardList.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		PackConfig[] array = new PackConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new PackConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((PackConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/PackConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load PackConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'PackConfig', please reimport config data");
		}
	}
}
