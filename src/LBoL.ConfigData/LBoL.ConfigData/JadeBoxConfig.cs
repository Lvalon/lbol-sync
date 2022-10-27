using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class JadeBoxConfig
{
	private static JadeBoxConfig[] _data = Array.Empty<JadeBoxConfig>();

	private static Dictionary<string, JadeBoxConfig> _IdTable = _data.ToDictionary((JadeBoxConfig elem) => elem.Id);

	public int Index { get; private set; }

	public string Id { get; private set; }

	public int Order { get; private set; }

	public IReadOnlyList<string> Group { get; private set; }

	public int? Value1 { get; private set; }

	public int? Value2 { get; private set; }

	public int? Value3 { get; private set; }

	public ManaGroup? Mana { get; private set; }

	public Keyword Keywords { get; private set; }

	public IReadOnlyList<string> RelativeEffects { get; private set; }

	public IReadOnlyList<string> RelativeCards { get; private set; }

	private JadeBoxConfig(int Index, string Id, int Order, IReadOnlyList<string> Group, int? Value1, int? Value2, int? Value3, ManaGroup? Mana, Keyword Keywords, IReadOnlyList<string> RelativeEffects, IReadOnlyList<string> RelativeCards)
	{
		this.Index = Index;
		this.Id = Id;
		this.Order = Order;
		this.Group = Group;
		this.Value1 = Value1;
		this.Value2 = Value2;
		this.Value3 = Value3;
		this.Mana = Mana;
		this.Keywords = Keywords;
		this.RelativeEffects = RelativeEffects;
		this.RelativeCards = RelativeCards;
	}

	public static IReadOnlyList<JadeBoxConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static JadeBoxConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		JadeBoxConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{JadeBoxConfig Index=" + ConfigDataManager.System_Int32.ToString(Index) + ", Id=" + ConfigDataManager.System_String.ToString(Id) + ", Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", Group=[" + string.Join(", ", Group.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], Value1=" + ((!Value1.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value1.Value)) + ", Value2=" + ((!Value2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value2.Value)) + ", Value3=" + ((!Value3.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value3.Value)) + ", Mana=" + ((!Mana.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(Mana.Value)) + ", Keywords=" + Keywords.ToString() + ", RelativeEffects=[" + string.Join(", ", RelativeEffects.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], RelativeCards=[" + string.Join(", ", RelativeCards.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		JadeBoxConfig[] array = new JadeBoxConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new JadeBoxConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), (Keyword)binaryReader.ReadInt64(), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((JadeBoxConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/JadeBoxConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load JadeBoxConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'JadeBoxConfig', please reimport config data");
		}
	}
}
