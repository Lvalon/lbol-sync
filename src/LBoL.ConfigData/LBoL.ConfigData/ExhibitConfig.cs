using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class ExhibitConfig
{
	private static ExhibitConfig[] _data = Array.Empty<ExhibitConfig>();

	private static Dictionary<string, ExhibitConfig> _IdTable = _data.ToDictionary((ExhibitConfig elem) => elem.Id);

	public int Index { get; private set; }

	public string Id { get; private set; }

	public int Order { get; private set; }

	public bool IsDebug { get; private set; }

	public bool IsPooled { get; private set; }

	public bool IsSentinel { get; private set; }

	public bool Revealable { get; private set; }

	public AppearanceType Appearance { get; private set; }

	public string Owner { get; private set; }

	public ExhibitLosableType LosableType { get; private set; }

	public Rarity Rarity { get; private set; }

	public int? Value1 { get; private set; }

	public int? Value2 { get; private set; }

	public int? Value3 { get; private set; }

	public ManaGroup? Mana { get; private set; }

	public ManaColor? BaseManaRequirement { get; private set; }

	public ManaColor? BaseManaColor { get; private set; }

	public int BaseManaAmount { get; private set; }

	public bool HasCounter { get; private set; }

	public int? InitialCounter { get; private set; }

	public Keyword Keywords { get; private set; }

	public IReadOnlyList<string> RelativeEffects { get; private set; }

	public IReadOnlyList<string> RelativeCards { get; private set; }

	private ExhibitConfig(int Index, string Id, int Order, bool IsDebug, bool IsPooled, bool IsSentinel, bool Revealable, AppearanceType Appearance, string Owner, ExhibitLosableType LosableType, Rarity Rarity, int? Value1, int? Value2, int? Value3, ManaGroup? Mana, ManaColor? BaseManaRequirement, ManaColor? BaseManaColor, int BaseManaAmount, bool HasCounter, int? InitialCounter, Keyword Keywords, IReadOnlyList<string> RelativeEffects, IReadOnlyList<string> RelativeCards)
	{
		this.Index = Index;
		this.Id = Id;
		this.Order = Order;
		this.IsDebug = IsDebug;
		this.IsPooled = IsPooled;
		this.IsSentinel = IsSentinel;
		this.Revealable = Revealable;
		this.Appearance = Appearance;
		this.Owner = Owner;
		this.LosableType = LosableType;
		this.Rarity = Rarity;
		this.Value1 = Value1;
		this.Value2 = Value2;
		this.Value3 = Value3;
		this.Mana = Mana;
		this.BaseManaRequirement = BaseManaRequirement;
		this.BaseManaColor = BaseManaColor;
		this.BaseManaAmount = BaseManaAmount;
		this.HasCounter = HasCounter;
		this.InitialCounter = InitialCounter;
		this.Keywords = Keywords;
		this.RelativeEffects = RelativeEffects;
		this.RelativeCards = RelativeCards;
	}

	public static IReadOnlyList<ExhibitConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static ExhibitConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		ExhibitConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{ExhibitConfig Index=" + ConfigDataManager.System_Int32.ToString(Index) + ", Id=" + ConfigDataManager.System_String.ToString(Id) + ", Order=" + ConfigDataManager.System_Int32.ToString(Order) + ", IsDebug=" + ConfigDataManager.System_Boolean.ToString(IsDebug) + ", IsPooled=" + ConfigDataManager.System_Boolean.ToString(IsPooled) + ", IsSentinel=" + ConfigDataManager.System_Boolean.ToString(IsSentinel) + ", Revealable=" + ConfigDataManager.System_Boolean.ToString(Revealable) + ", Appearance=" + Appearance.ToString() + ", Owner=" + ConfigDataManager.System_String.ToString(Owner) + ", LosableType=" + LosableType.ToString() + ", Rarity=" + Rarity.ToString() + ", Value1=" + ((!Value1.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value1.Value)) + ", Value2=" + ((!Value2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value2.Value)) + ", Value3=" + ((!Value3.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value3.Value)) + ", Mana=" + ((!Mana.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(Mana.Value)) + ", BaseManaRequirement=" + ((!BaseManaRequirement.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaColor.ToString(BaseManaRequirement.Value)) + ", BaseManaColor=" + ((!BaseManaColor.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaColor.ToString(BaseManaColor.Value)) + ", BaseManaAmount=" + ConfigDataManager.System_Int32.ToString(BaseManaAmount) + ", HasCounter=" + ConfigDataManager.System_Boolean.ToString(HasCounter) + ", InitialCounter=" + ((!InitialCounter.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(InitialCounter.Value)) + ", Keywords=" + Keywords.ToString() + ", RelativeEffects=[" + string.Join(", ", RelativeEffects.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], RelativeCards=[" + string.Join(", ", RelativeCards.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		ExhibitConfig[] array = new ExhibitConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new ExhibitConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), (AppearanceType)binaryReader.ReadInt32(), ConfigDataManager.System_String.ReadFrom(binaryReader), (ExhibitLosableType)binaryReader.ReadInt32(), (Rarity)binaryReader.ReadInt32(), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaColor?)null) : new ManaColor?(ConfigDataManager.LBoL_Base_ManaColor.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaColor?)null) : new ManaColor?(ConfigDataManager.LBoL_Base_ManaColor.ReadFrom(binaryReader)), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (Keyword)binaryReader.ReadInt64(), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((ExhibitConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/ExhibitConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load ExhibitConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'ExhibitConfig', please reimport config data");
		}
	}
}
