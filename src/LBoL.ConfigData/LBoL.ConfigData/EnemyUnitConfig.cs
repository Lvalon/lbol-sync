using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class EnemyUnitConfig
{
	private static EnemyUnitConfig[] _data = Array.Empty<EnemyUnitConfig>();

	private static Dictionary<string, EnemyUnitConfig> _IdTable = _data.ToDictionary((EnemyUnitConfig elem) => elem.Id);

	public string Id { get; private set; }

	public bool RealName { get; private set; }

	public bool OnlyLore { get; private set; }

	public IReadOnlyList<ManaColor> BaseManaColor { get; private set; }

	public int Order { get; private set; }

	public string ModleName { get; private set; }

	public string NarrativeColor { get; private set; }

	public EnemyType Type { get; private set; }

	public bool IsPreludeOpponent { get; private set; }

	public float? HpLength { get; private set; }

	public int? MaxHpAdd { get; private set; }

	public int MaxHp { get; private set; }

	public int? Damage1 { get; private set; }

	public int? Damage2 { get; private set; }

	public int? Damage3 { get; private set; }

	public int? Damage4 { get; private set; }

	public int? Power { get; private set; }

	public int? Defend { get; private set; }

	public int? Count1 { get; private set; }

	public int? Count2 { get; private set; }

	public int? MaxHpHard { get; private set; }

	public int? Damage1Hard { get; private set; }

	public int? Damage2Hard { get; private set; }

	public int? Damage3Hard { get; private set; }

	public int? Damage4Hard { get; private set; }

	public int? PowerHard { get; private set; }

	public int? DefendHard { get; private set; }

	public int? Count1Hard { get; private set; }

	public int? Count2Hard { get; private set; }

	public int? MaxHpLunatic { get; private set; }

	public int? Damage1Lunatic { get; private set; }

	public int? Damage2Lunatic { get; private set; }

	public int? Damage3Lunatic { get; private set; }

	public int? Damage4Lunatic { get; private set; }

	public int? PowerLunatic { get; private set; }

	public int? DefendLunatic { get; private set; }

	public int? Count1Lunatic { get; private set; }

	public int? Count2Lunatic { get; private set; }

	public MinMax PowerLoot { get; private set; }

	public MinMax BluePointLoot { get; private set; }

	public IReadOnlyList<string> Gun1 { get; private set; }

	public IReadOnlyList<string> Gun2 { get; private set; }

	public IReadOnlyList<string> Gun3 { get; private set; }

	public IReadOnlyList<string> Gun4 { get; private set; }

	public bool IsHidden { get; private set; }

	public string LibraryClass { get; private set; }

	public int LibraryClassOrder { get; private set; }

	private EnemyUnitConfig(string Id, bool RealName, bool OnlyLore, IReadOnlyList<ManaColor> BaseManaColor, int Order, string ModleName, string NarrativeColor, EnemyType Type, bool IsPreludeOpponent, float? HpLength, int? MaxHpAdd, int MaxHp, int? Damage1, int? Damage2, int? Damage3, int? Damage4, int? Power, int? Defend, int? Count1, int? Count2, int? MaxHpHard, int? Damage1Hard, int? Damage2Hard, int? Damage3Hard, int? Damage4Hard, int? PowerHard, int? DefendHard, int? Count1Hard, int? Count2Hard, int? MaxHpLunatic, int? Damage1Lunatic, int? Damage2Lunatic, int? Damage3Lunatic, int? Damage4Lunatic, int? PowerLunatic, int? DefendLunatic, int? Count1Lunatic, int? Count2Lunatic, MinMax PowerLoot, MinMax BluePointLoot, IReadOnlyList<string> Gun1, IReadOnlyList<string> Gun2, IReadOnlyList<string> Gun3, IReadOnlyList<string> Gun4, bool IsHidden, string LibraryClass, int LibraryClassOrder)
	{
		this.Id = Id;
		this.RealName = RealName;
		this.OnlyLore = OnlyLore;
		this.BaseManaColor = BaseManaColor;
		this.Order = Order;
		this.ModleName = ModleName;
		this.NarrativeColor = NarrativeColor;
		this.Type = Type;
		this.IsPreludeOpponent = IsPreludeOpponent;
		this.HpLength = HpLength;
		this.MaxHpAdd = MaxHpAdd;
		this.MaxHp = MaxHp;
		this.Damage1 = Damage1;
		this.Damage2 = Damage2;
		this.Damage3 = Damage3;
		this.Damage4 = Damage4;
		this.Power = Power;
		this.Defend = Defend;
		this.Count1 = Count1;
		this.Count2 = Count2;
		this.MaxHpHard = MaxHpHard;
		this.Damage1Hard = Damage1Hard;
		this.Damage2Hard = Damage2Hard;
		this.Damage3Hard = Damage3Hard;
		this.Damage4Hard = Damage4Hard;
		this.PowerHard = PowerHard;
		this.DefendHard = DefendHard;
		this.Count1Hard = Count1Hard;
		this.Count2Hard = Count2Hard;
		this.MaxHpLunatic = MaxHpLunatic;
		this.Damage1Lunatic = Damage1Lunatic;
		this.Damage2Lunatic = Damage2Lunatic;
		this.Damage3Lunatic = Damage3Lunatic;
		this.Damage4Lunatic = Damage4Lunatic;
		this.PowerLunatic = PowerLunatic;
		this.DefendLunatic = DefendLunatic;
		this.Count1Lunatic = Count1Lunatic;
		this.Count2Lunatic = Count2Lunatic;
		this.PowerLoot = PowerLoot;
		this.BluePointLoot = BluePointLoot;
		this.Gun1 = Gun1;
		this.Gun2 = Gun2;
		this.Gun3 = Gun3;
		this.Gun4 = Gun4;
		this.IsHidden = IsHidden;
		this.LibraryClass = LibraryClass;
		this.LibraryClassOrder = LibraryClassOrder;
	}

	public static IReadOnlyList<EnemyUnitConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static EnemyUnitConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		EnemyUnitConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{EnemyUnitConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", RealName=" + ConfigDataManager.System_Boolean.ToString(RealName) + ", OnlyLore=" + ConfigDataManager.System_Boolean.ToString(OnlyLore) + ", BaseManaColor=[" + string.Join(", ", BaseManaColor.Select((ManaColor v1) => ConfigDataManager.LBoL_Base_ManaColor.ToString(v1))) + "], Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", ModleName=" + ConfigDataManager.System_String.ToString(ModleName) + ", NarrativeColor=" + ConfigDataManager.System_String.ToString(NarrativeColor) + ", Type=" + Type.ToString() + ", IsPreludeOpponent=" + ConfigDataManager.System_Boolean.ToString(IsPreludeOpponent) + ", HpLength=" + ((!HpLength.HasValue) ? "null" : ConfigDataManager.System_Single.ToString(HpLength.Value)) + ", MaxHpAdd=" + ((!MaxHpAdd.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(MaxHpAdd.Value)) + ", MaxHp=" + ConfigDataManager.System_Int32.ToString(MaxHp) + ", Damage1=" + ((!Damage1.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage1.Value)) + ", Damage2=" + ((!Damage2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage2.Value)) + ", Damage3=" + ((!Damage3.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage3.Value)) + ", Damage4=" + ((!Damage4.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage4.Value)) + ", Power=" + ((!Power.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Power.Value)) + ", Defend=" + ((!Defend.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Defend.Value)) + ", Count1=" + ((!Count1.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Count1.Value)) + ", Count2=" + ((!Count2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Count2.Value)) + ", MaxHpHard=" + ((!MaxHpHard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(MaxHpHard.Value)) + ", Damage1Hard=" + ((!Damage1Hard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage1Hard.Value)) + ", Damage2Hard=" + ((!Damage2Hard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage2Hard.Value)) + ", Damage3Hard=" + ((!Damage3Hard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage3Hard.Value)) + ", Damage4Hard=" + ((!Damage4Hard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage4Hard.Value)) + ", PowerHard=" + ((!PowerHard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(PowerHard.Value)) + ", DefendHard=" + ((!DefendHard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(DefendHard.Value)) + ", Count1Hard=" + ((!Count1Hard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Count1Hard.Value)) + ", Count2Hard=" + ((!Count2Hard.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Count2Hard.Value)) + ", MaxHpLunatic=" + ((!MaxHpLunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(MaxHpLunatic.Value)) + ", Damage1Lunatic=" + ((!Damage1Lunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage1Lunatic.Value)) + ", Damage2Lunatic=" + ((!Damage2Lunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage2Lunatic.Value)) + ", Damage3Lunatic=" + ((!Damage3Lunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage3Lunatic.Value)) + ", Damage4Lunatic=" + ((!Damage4Lunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage4Lunatic.Value)) + ", PowerLunatic=" + ((!PowerLunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(PowerLunatic.Value)) + ", DefendLunatic=" + ((!DefendLunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(DefendLunatic.Value)) + ", Count1Lunatic=" + ((!Count1Lunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Count1Lunatic.Value)) + ", Count2Lunatic=" + ((!Count2Lunatic.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Count2Lunatic.Value)) + ", PowerLoot=" + ConfigDataManager.LBoL_Base_MinMax.ToString(PowerLoot) + ", BluePointLoot=" + ConfigDataManager.LBoL_Base_MinMax.ToString(BluePointLoot) + ", Gun1=[" + string.Join(", ", Gun1.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], Gun2=[" + string.Join(", ", Gun2.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], Gun3=[" + string.Join(", ", Gun3.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], Gun4=[" + string.Join(", ", Gun4.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], IsHidden=" + ConfigDataManager.System_Boolean.ToString(IsHidden) + ", LibraryClass=" + ConfigDataManager.System_String.ToString(LibraryClass) + ", LibraryClassOrder=" + ConfigDataManager.System_Int32.ToString(LibraryClassOrder) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		EnemyUnitConfig[] array = new EnemyUnitConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new EnemyUnitConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.LBoL_Base_ManaColor.ReadFrom(r1)), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), (EnemyType)binaryReader.ReadInt32(), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((float?)null) : new float?(ConfigDataManager.System_Single.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), ConfigDataManager.System_Int32.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), ConfigDataManager.LBoL_Base_MinMax.ReadFrom(binaryReader), ConfigDataManager.LBoL_Base_MinMax.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((EnemyUnitConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/EnemyUnitConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load EnemyUnitConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'EnemyUnitConfig', please reimport config data");
		}
	}
}
