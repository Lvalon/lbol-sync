using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class PlayerUnitConfig
{
	private static PlayerUnitConfig[] _data = Array.Empty<PlayerUnitConfig>();

	private static Dictionary<string, PlayerUnitConfig> _IdTable = _data.ToDictionary((PlayerUnitConfig elem) => elem.Id);

	public string Id { get; private set; }

	public bool HasHomeName { get; private set; }

	public string ModleName { get; private set; }

	public int Order { get; private set; }

	public int ShowOrder { get; private set; }

	public int? UnlockLevel { get; private set; }

	public bool IsSelectable { get; private set; }

	public int? BasicRingOrder { get; private set; }

	public ManaColor LeftColor { get; private set; }

	public ManaColor RightColor { get; private set; }

	public ManaGroup InitialMana { get; private set; }

	public string NarrativeColor { get; private set; }

	public int MaxHp { get; private set; }

	public int InitialMoney { get; private set; }

	public int InitialPower { get; private set; }

	public string UltimateSkillA { get; private set; }

	public string UltimateSkillB { get; private set; }

	public string ExhibitA { get; private set; }

	public string ExhibitB { get; private set; }

	public IReadOnlyList<string> DeckA { get; private set; }

	public IReadOnlyList<string> DeckB { get; private set; }

	public int DifficultyA { get; private set; }

	public int DifficultyB { get; private set; }

	private PlayerUnitConfig(string Id, bool HasHomeName, string ModleName, int Order, int ShowOrder, int? UnlockLevel, bool IsSelectable, int? BasicRingOrder, ManaColor LeftColor, ManaColor RightColor, ManaGroup InitialMana, string NarrativeColor, int MaxHp, int InitialMoney, int InitialPower, string UltimateSkillA, string UltimateSkillB, string ExhibitA, string ExhibitB, IReadOnlyList<string> DeckA, IReadOnlyList<string> DeckB, int DifficultyA, int DifficultyB)
	{
		this.Id = Id;
		this.HasHomeName = HasHomeName;
		this.ModleName = ModleName;
		this.Order = Order;
		this.ShowOrder = ShowOrder;
		this.UnlockLevel = UnlockLevel;
		this.IsSelectable = IsSelectable;
		this.BasicRingOrder = BasicRingOrder;
		this.LeftColor = LeftColor;
		this.RightColor = RightColor;
		this.InitialMana = InitialMana;
		this.NarrativeColor = NarrativeColor;
		this.MaxHp = MaxHp;
		this.InitialMoney = InitialMoney;
		this.InitialPower = InitialPower;
		this.UltimateSkillA = UltimateSkillA;
		this.UltimateSkillB = UltimateSkillB;
		this.ExhibitA = ExhibitA;
		this.ExhibitB = ExhibitB;
		this.DeckA = DeckA;
		this.DeckB = DeckB;
		this.DifficultyA = DifficultyA;
		this.DifficultyB = DifficultyB;
	}

	public static IReadOnlyList<PlayerUnitConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static PlayerUnitConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		PlayerUnitConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{PlayerUnitConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", HasHomeName=" + ConfigDataManager.System_Boolean.ToString(HasHomeName) + ", ModleName=" + ConfigDataManager.System_String.ToString(ModleName) + ", Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", ShowOrder=" + ConfigDataManager.System_Int32.ToString(ShowOrder) + ", UnlockLevel=" + ((!UnlockLevel.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UnlockLevel.Value)) + ", IsSelectable=" + ConfigDataManager.System_Boolean.ToString(IsSelectable) + ", BasicRingOrder=" + ((!BasicRingOrder.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(BasicRingOrder.Value)) + ", LeftColor=" + ConfigDataManager.LBoL_Base_ManaColor.ToString(LeftColor) + ", RightColor=" + ConfigDataManager.LBoL_Base_ManaColor.ToString(RightColor) + ", InitialMana=" + ConfigDataManager.LBoL_Base_ManaGroup.ToString(InitialMana) + ", NarrativeColor=" + ConfigDataManager.System_String.ToString(NarrativeColor) + ", MaxHp=" + ConfigDataManager.System_Int32.ToString(MaxHp) + ", InitialMoney=" + ConfigDataManager.System_Int32.ToString(InitialMoney) + ", InitialPower=" + ConfigDataManager.System_Int32.ToString(InitialPower) + ", UltimateSkillA=" + ConfigDataManager.System_String.ToString(UltimateSkillA) + ", UltimateSkillB=" + ConfigDataManager.System_String.ToString(UltimateSkillB) + ", ExhibitA=" + ConfigDataManager.System_String.ToString(ExhibitA) + ", ExhibitB=" + ConfigDataManager.System_String.ToString(ExhibitB) + ", DeckA=[" + string.Join(", ", DeckA.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], DeckB=[" + string.Join(", ", DeckB.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], DifficultyA=" + ConfigDataManager.System_Int32.ToString(DifficultyA) + ", DifficultyB=" + ConfigDataManager.System_Int32.ToString(DifficultyB) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		PlayerUnitConfig[] array = new PlayerUnitConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new PlayerUnitConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), ConfigDataManager.LBoL_Base_ManaColor.ReadFrom(binaryReader), ConfigDataManager.LBoL_Base_ManaColor.ReadFrom(binaryReader), ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((PlayerUnitConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/PlayerUnitConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load PlayerUnitConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'PlayerUnitConfig', please reimport config data");
		}
	}
}
