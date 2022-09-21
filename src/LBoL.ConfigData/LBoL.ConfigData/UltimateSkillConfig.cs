using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class UltimateSkillConfig
{
	private static UltimateSkillConfig[] _data = Array.Empty<UltimateSkillConfig>();

	private static Dictionary<string, UltimateSkillConfig> _IdTable = _data.ToDictionary((UltimateSkillConfig elem) => elem.Id);

	public string Id { get; private set; }

	public int Order { get; private set; }

	public int PowerCost { get; private set; }

	public int PowerPerLevel { get; private set; }

	public int MaxPowerLevel { get; private set; }

	public UsRepeatableType RepeatableType { get; private set; }

	public int Damage { get; private set; }

	public int Value1 { get; private set; }

	public int Value2 { get; private set; }

	public Keyword Keywords { get; private set; }

	public IReadOnlyList<string> RelativeEffects { get; private set; }

	public IReadOnlyList<string> RelativeCards { get; private set; }

	private UltimateSkillConfig(string Id, int Order, int PowerCost, int PowerPerLevel, int MaxPowerLevel, UsRepeatableType RepeatableType, int Damage, int Value1, int Value2, Keyword Keywords, IReadOnlyList<string> RelativeEffects, IReadOnlyList<string> RelativeCards)
	{
		this.Id = Id;
		this.Order = Order;
		this.PowerCost = PowerCost;
		this.PowerPerLevel = PowerPerLevel;
		this.MaxPowerLevel = MaxPowerLevel;
		this.RepeatableType = RepeatableType;
		this.Damage = Damage;
		this.Value1 = Value1;
		this.Value2 = Value2;
		this.Keywords = Keywords;
		this.RelativeEffects = RelativeEffects;
		this.RelativeCards = RelativeCards;
	}

	public static IReadOnlyList<UltimateSkillConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static UltimateSkillConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		UltimateSkillConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{UltimateSkillConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", PowerCost=" + ConfigDataManager.System_Int32.ToString(PowerCost) + ", PowerPerLevel=" + ConfigDataManager.System_Int32.ToString(PowerPerLevel) + ", MaxPowerLevel=" + ConfigDataManager.System_Int32.ToString(MaxPowerLevel) + ", RepeatableType=" + RepeatableType.ToString() + ", Damage=" + ConfigDataManager.System_Int32.ToString(Damage) + ", Value1=" + ConfigDataManager.System_Int32.ToString(Value1) + ", Value2=" + ConfigDataManager.System_Int32.ToString(Value2) + ", Keywords=" + Keywords.ToString() + ", RelativeEffects=[" + string.Join(", ", RelativeEffects.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], RelativeCards=[" + string.Join(", ", RelativeCards.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		UltimateSkillConfig[] array = new UltimateSkillConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new UltimateSkillConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), (UsRepeatableType)binaryReader.ReadInt32(), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), (Keyword)binaryReader.ReadInt64(), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((UltimateSkillConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/UltimateSkillConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load UltimateSkillConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'UltimateSkillConfig', please reimport config data");
		}
	}
}
