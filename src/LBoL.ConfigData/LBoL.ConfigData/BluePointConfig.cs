using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class BluePointConfig
{
	private static BluePointConfig[] _data = Array.Empty<BluePointConfig>();

	private static Dictionary<string, BluePointConfig> _IdTable = _data.ToDictionary((BluePointConfig elem) => elem.Id);

	public string Id { get; private set; }

	public int? BluePoint { get; private set; }

	private BluePointConfig(string Id, int? BluePoint)
	{
		this.Id = Id;
		this.BluePoint = BluePoint;
	}

	public static IReadOnlyList<BluePointConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static BluePointConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		BluePointConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{BluePointConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", BluePoint=" + ((!BluePoint.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(BluePoint.Value)) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		BluePointConfig[] array = new BluePointConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new BluePointConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((BluePointConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/BluePointConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load BluePointConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'BluePointConfig', please reimport config data");
		}
	}
}
