using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class CardConfig
{
	private static CardConfig[] _data = Array.Empty<CardConfig>();

	private static Dictionary<string, CardConfig> _IdTable = _data.ToDictionary((CardConfig elem) => elem.Id);

	public int Index { get; private set; }

	public string Id { get; private set; }

	public int Order { get; private set; }

	public bool AutoPerform { get; private set; }

	public string[][] Perform { get; private set; }

	public string GunName { get; private set; }

	public string GunNameBurst { get; private set; }

	public int DebugLevel { get; private set; }

	public bool Revealable { get; private set; }

	public bool IsPooled { get; private set; }

	public bool HideMesuem { get; private set; }

	public bool FindInBattle { get; private set; }

	public bool IsUpgradable { get; private set; }

	public Rarity Rarity { get; private set; }

	public CardType Type { get; private set; }

	public TargetType? TargetType { get; private set; }

	public IReadOnlyList<ManaColor> Colors { get; private set; }

	public bool IsXCost { get; private set; }

	public ManaGroup Cost { get; private set; }

	public ManaGroup? UpgradedCost { get; private set; }

	public ManaGroup? Kicker { get; private set; }

	public ManaGroup? UpgradedKicker { get; private set; }

	public int? MoneyCost { get; private set; }

	public int? Damage { get; private set; }

	public int? UpgradedDamage { get; private set; }

	public int? Block { get; private set; }

	public int? UpgradedBlock { get; private set; }

	public int? Shield { get; private set; }

	public int? UpgradedShield { get; private set; }

	public int? Value1 { get; private set; }

	public int? UpgradedValue1 { get; private set; }

	public int? Value2 { get; private set; }

	public int? UpgradedValue2 { get; private set; }

	public ManaGroup? Mana { get; private set; }

	public ManaGroup? UpgradedMana { get; private set; }

	public int? Scry { get; private set; }

	public int? UpgradedScry { get; private set; }

	public int? ToolPlayableTimes { get; private set; }

	public int? Loyalty { get; private set; }

	public int? UpgradedLoyalty { get; private set; }

	public int? PassiveCost { get; private set; }

	public int? UpgradedPassiveCost { get; private set; }

	public int? ActiveCost { get; private set; }

	public int? UpgradedActiveCost { get; private set; }

	public int? ActiveCost2 { get; private set; }

	public int? UpgradedActiveCost2 { get; private set; }

	public int? UltimateCost { get; private set; }

	public int? UpgradedUltimateCost { get; private set; }

	public Keyword Keywords { get; private set; }

	public Keyword UpgradedKeywords { get; private set; }

	public bool EmptyDescription { get; private set; }

	public Keyword RelativeKeyword { get; private set; }

	public Keyword UpgradedRelativeKeyword { get; private set; }

	public IReadOnlyList<string> RelativeEffects { get; private set; }

	public IReadOnlyList<string> UpgradedRelativeEffects { get; private set; }

	public IReadOnlyList<string> RelativeCards { get; private set; }

	public IReadOnlyList<string> UpgradedRelativeCards { get; private set; }

	public string Owner { get; private set; }

	public string Pack { get; private set; }

	public string ImageId { get; private set; }

	public string UpgradeImageId { get; private set; }

	public bool Unfinished { get; private set; }

	public string Illustrator { get; private set; }

	public IReadOnlyList<string> SubIllustrator { get; private set; }

	private CardConfig(int Index, string Id, int Order, bool AutoPerform, string[][] Perform, string GunName, string GunNameBurst, int DebugLevel, bool Revealable, bool IsPooled, bool HideMesuem, bool FindInBattle, bool IsUpgradable, Rarity Rarity, CardType Type, TargetType? TargetType, IReadOnlyList<ManaColor> Colors, bool IsXCost, ManaGroup Cost, ManaGroup? UpgradedCost, ManaGroup? Kicker, ManaGroup? UpgradedKicker, int? MoneyCost, int? Damage, int? UpgradedDamage, int? Block, int? UpgradedBlock, int? Shield, int? UpgradedShield, int? Value1, int? UpgradedValue1, int? Value2, int? UpgradedValue2, ManaGroup? Mana, ManaGroup? UpgradedMana, int? Scry, int? UpgradedScry, int? ToolPlayableTimes, int? Loyalty, int? UpgradedLoyalty, int? PassiveCost, int? UpgradedPassiveCost, int? ActiveCost, int? UpgradedActiveCost, int? ActiveCost2, int? UpgradedActiveCost2, int? UltimateCost, int? UpgradedUltimateCost, Keyword Keywords, Keyword UpgradedKeywords, bool EmptyDescription, Keyword RelativeKeyword, Keyword UpgradedRelativeKeyword, IReadOnlyList<string> RelativeEffects, IReadOnlyList<string> UpgradedRelativeEffects, IReadOnlyList<string> RelativeCards, IReadOnlyList<string> UpgradedRelativeCards, string Owner, string Pack, string ImageId, string UpgradeImageId, bool Unfinished, string Illustrator, IReadOnlyList<string> SubIllustrator)
	{
		this.Index = Index;
		this.Id = Id;
		this.Order = Order;
		this.AutoPerform = AutoPerform;
		this.Perform = Perform;
		this.GunName = GunName;
		this.GunNameBurst = GunNameBurst;
		this.DebugLevel = DebugLevel;
		this.Revealable = Revealable;
		this.IsPooled = IsPooled;
		this.HideMesuem = HideMesuem;
		this.FindInBattle = FindInBattle;
		this.IsUpgradable = IsUpgradable;
		this.Rarity = Rarity;
		this.Type = Type;
		this.TargetType = TargetType;
		this.Colors = Colors;
		this.IsXCost = IsXCost;
		this.Cost = Cost;
		this.UpgradedCost = UpgradedCost;
		this.Kicker = Kicker;
		this.UpgradedKicker = UpgradedKicker;
		this.MoneyCost = MoneyCost;
		this.Damage = Damage;
		this.UpgradedDamage = UpgradedDamage;
		this.Block = Block;
		this.UpgradedBlock = UpgradedBlock;
		this.Shield = Shield;
		this.UpgradedShield = UpgradedShield;
		this.Value1 = Value1;
		this.UpgradedValue1 = UpgradedValue1;
		this.Value2 = Value2;
		this.UpgradedValue2 = UpgradedValue2;
		this.Mana = Mana;
		this.UpgradedMana = UpgradedMana;
		this.Scry = Scry;
		this.UpgradedScry = UpgradedScry;
		this.ToolPlayableTimes = ToolPlayableTimes;
		this.Loyalty = Loyalty;
		this.UpgradedLoyalty = UpgradedLoyalty;
		this.PassiveCost = PassiveCost;
		this.UpgradedPassiveCost = UpgradedPassiveCost;
		this.ActiveCost = ActiveCost;
		this.UpgradedActiveCost = UpgradedActiveCost;
		this.ActiveCost2 = ActiveCost2;
		this.UpgradedActiveCost2 = UpgradedActiveCost2;
		this.UltimateCost = UltimateCost;
		this.UpgradedUltimateCost = UpgradedUltimateCost;
		this.Keywords = Keywords;
		this.UpgradedKeywords = UpgradedKeywords;
		this.EmptyDescription = EmptyDescription;
		this.RelativeKeyword = RelativeKeyword;
		this.UpgradedRelativeKeyword = UpgradedRelativeKeyword;
		this.RelativeEffects = RelativeEffects;
		this.UpgradedRelativeEffects = UpgradedRelativeEffects;
		this.RelativeCards = RelativeCards;
		this.UpgradedRelativeCards = UpgradedRelativeCards;
		this.Owner = Owner;
		this.Pack = Pack;
		this.ImageId = ImageId;
		this.UpgradeImageId = UpgradeImageId;
		this.Unfinished = Unfinished;
		this.Illustrator = Illustrator;
		this.SubIllustrator = SubIllustrator;
	}

	public static IReadOnlyList<CardConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static CardConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		CardConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{CardConfig Index=" + ConfigDataManager.System_Int32.ToString(Index) + ", Id=" + ConfigDataManager.System_String.ToString(Id) + ", Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", AutoPerform=" + ConfigDataManager.System_Boolean.ToString(AutoPerform) + ", Perform=[" + string.Join(", ", Perform.Select((string[] v2) => "[" + string.Join(", ", v2.Select((string text) => ConfigDataManager.System_String.ToString(text))) + "]")) + "], GunName=" + ConfigDataManager.System_String.ToString(GunName) + ", GunNameBurst=" + ConfigDataManager.System_String.ToString(GunNameBurst) + ", DebugLevel=" + ConfigDataManager.System_Int32.ToString(DebugLevel) + ", Revealable=" + ConfigDataManager.System_Boolean.ToString(Revealable) + ", IsPooled=" + ConfigDataManager.System_Boolean.ToString(IsPooled) + ", HideMesuem=" + ConfigDataManager.System_Boolean.ToString(HideMesuem) + ", FindInBattle=" + ConfigDataManager.System_Boolean.ToString(FindInBattle) + ", IsUpgradable=" + ConfigDataManager.System_Boolean.ToString(IsUpgradable) + ", Rarity=" + Rarity.ToString() + ", Type=" + Type.ToString() + ", TargetType=" + ((!TargetType.HasValue) ? "null" : TargetType.Value.ToString()) + ", Colors=[" + string.Join(", ", Colors.Select((ManaColor v1) => ConfigDataManager.LBoL_Base_ManaColor.ToString(v1))) + "], IsXCost=" + ConfigDataManager.System_Boolean.ToString(IsXCost) + ", Cost=" + ConfigDataManager.LBoL_Base_ManaGroup.ToString(Cost) + ", UpgradedCost=" + ((!UpgradedCost.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(UpgradedCost.Value)) + ", Kicker=" + ((!Kicker.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(Kicker.Value)) + ", UpgradedKicker=" + ((!UpgradedKicker.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(UpgradedKicker.Value)) + ", MoneyCost=" + ((!MoneyCost.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(MoneyCost.Value)) + ", Damage=" + ((!Damage.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage.Value)) + ", UpgradedDamage=" + ((!UpgradedDamage.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedDamage.Value)) + ", Block=" + ((!Block.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Block.Value)) + ", UpgradedBlock=" + ((!UpgradedBlock.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedBlock.Value)) + ", Shield=" + ((!Shield.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Shield.Value)) + ", UpgradedShield=" + ((!UpgradedShield.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedShield.Value)) + ", Value1=" + ((!Value1.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value1.Value)) + ", UpgradedValue1=" + ((!UpgradedValue1.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedValue1.Value)) + ", Value2=" + ((!Value2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value2.Value)) + ", UpgradedValue2=" + ((!UpgradedValue2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedValue2.Value)) + ", Mana=" + ((!Mana.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(Mana.Value)) + ", UpgradedMana=" + ((!UpgradedMana.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(UpgradedMana.Value)) + ", Scry=" + ((!Scry.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Scry.Value)) + ", UpgradedScry=" + ((!UpgradedScry.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedScry.Value)) + ", ToolPlayableTimes=" + ((!ToolPlayableTimes.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(ToolPlayableTimes.Value)) + ", Loyalty=" + ((!Loyalty.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Loyalty.Value)) + ", UpgradedLoyalty=" + ((!UpgradedLoyalty.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedLoyalty.Value)) + ", PassiveCost=" + ((!PassiveCost.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(PassiveCost.Value)) + ", UpgradedPassiveCost=" + ((!UpgradedPassiveCost.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedPassiveCost.Value)) + ", ActiveCost=" + ((!ActiveCost.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(ActiveCost.Value)) + ", UpgradedActiveCost=" + ((!UpgradedActiveCost.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedActiveCost.Value)) + ", ActiveCost2=" + ((!ActiveCost2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(ActiveCost2.Value)) + ", UpgradedActiveCost2=" + ((!UpgradedActiveCost2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedActiveCost2.Value)) + ", UltimateCost=" + ((!UltimateCost.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UltimateCost.Value)) + ", UpgradedUltimateCost=" + ((!UpgradedUltimateCost.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(UpgradedUltimateCost.Value)) + ", Keywords=" + Keywords.ToString() + ", UpgradedKeywords=" + UpgradedKeywords.ToString() + ", EmptyDescription=" + ConfigDataManager.System_Boolean.ToString(EmptyDescription) + ", RelativeKeyword=" + RelativeKeyword.ToString() + ", UpgradedRelativeKeyword=" + UpgradedRelativeKeyword.ToString() + ", RelativeEffects=[" + string.Join(", ", RelativeEffects.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], UpgradedRelativeEffects=[" + string.Join(", ", UpgradedRelativeEffects.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], RelativeCards=[" + string.Join(", ", RelativeCards.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], UpgradedRelativeCards=[" + string.Join(", ", UpgradedRelativeCards.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], Owner=" + ConfigDataManager.System_String.ToString(Owner) + ", Pack=" + ConfigDataManager.System_String.ToString(Pack) + ", ImageId=" + ConfigDataManager.System_String.ToString(ImageId) + ", UpgradeImageId=" + ConfigDataManager.System_String.ToString(UpgradeImageId) + ", Unfinished=" + ConfigDataManager.System_Boolean.ToString(Unfinished) + ", Illustrator=" + ConfigDataManager.System_String.ToString(Illustrator) + ", SubIllustrator=[" + string.Join(", ", SubIllustrator.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		CardConfig[] array = new CardConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new CardConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_String.ReadFrom(reader))), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), (Rarity)binaryReader.ReadInt32(), (CardType)binaryReader.ReadInt32(), (!binaryReader.ReadBoolean()) ? ((TargetType?)null) : new TargetType?((TargetType)binaryReader.ReadInt32()), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.LBoL_Base_ManaColor.ReadFrom(r1)), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (Keyword)binaryReader.ReadInt64(), (Keyword)binaryReader.ReadInt64(), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), (Keyword)binaryReader.ReadInt64(), (Keyword)binaryReader.ReadInt64(), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((CardConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/CardConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load CardConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'CardConfig', please reimport config data");
		}
	}
}
