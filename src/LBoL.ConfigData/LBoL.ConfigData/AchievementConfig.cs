using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class AchievementConfig
{
	private static AchievementConfig[] _data = Array.Empty<AchievementConfig>();

	private static Dictionary<string, AchievementConfig> _IdTable = _data.ToDictionary((AchievementConfig elem) => elem.Id);

	public int Order { get; private set; }

	public string Id { get; private set; }

	public bool Hidden { get; private set; }

	private AchievementConfig(int Order, string Id, bool Hidden)
	{
		this.Order = Order;
		this.Id = Id;
		this.Hidden = Hidden;
	}

	public static IReadOnlyList<AchievementConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static AchievementConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		AchievementConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{AchievementConfig Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", Id=" + ConfigDataManager.System_String.ToString(Id) + ", Hidden=" + ConfigDataManager.System_Boolean.ToString(Hidden) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		AchievementConfig[] array = new AchievementConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new AchievementConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((AchievementConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/AchievementConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load AchievementConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'AchievementConfig', please reimport config data");
		}
	}
}
