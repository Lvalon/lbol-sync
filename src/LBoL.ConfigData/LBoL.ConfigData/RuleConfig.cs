using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class RuleConfig
{
	private static RuleConfig[] _data = Array.Empty<RuleConfig>();

	private static Dictionary<string, RuleConfig> _IdTable = _data.ToDictionary((RuleConfig elem) => elem.Id);

	public int Order { get; private set; }

	public string Id { get; private set; }

	public IReadOnlyList<string> CardIds { get; private set; }

	public IReadOnlyList<string> ExhibitIds { get; private set; }

	private RuleConfig(int Order, string Id, IReadOnlyList<string> CardIds, IReadOnlyList<string> ExhibitIds)
	{
		this.Order = Order;
		this.Id = Id;
		this.CardIds = CardIds;
		this.ExhibitIds = ExhibitIds;
	}

	public static IReadOnlyList<RuleConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static RuleConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		RuleConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{RuleConfig Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", Id=" + ConfigDataManager.System_String.ToString(Id) + ", CardIds=[" + string.Join(", ", CardIds.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], ExhibitIds=[" + string.Join(", ", ExhibitIds.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		RuleConfig[] array = new RuleConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new RuleConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((RuleConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/RuleConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load RuleConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'RuleConfig', please reimport config data");
		}
	}
}
