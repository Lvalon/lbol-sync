using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class DollConfig
{
	private static DollConfig[] _data = Array.Empty<DollConfig>();

	private static Dictionary<string, DollConfig> _IdTable = _data.ToDictionary((DollConfig elem) => elem.Id);

	public string Id { get; private set; }

	public bool Flip { get; private set; }

	public int? Damage { get; private set; }

	public int? Value1 { get; private set; }

	public int? Value2 { get; private set; }

	public ManaGroup? Mana { get; private set; }

	public bool Usable { get; private set; }

	public bool HasMagic { get; private set; }

	public int InitialMagic { get; private set; }

	public int MagicCost { get; private set; }

	public int MaxMagic { get; private set; }

	public Keyword Keywords { get; private set; }

	public IReadOnlyList<string> RelativeEffects { get; private set; }

	private DollConfig(string Id, bool Flip, int? Damage, int? Value1, int? Value2, ManaGroup? Mana, bool Usable, bool HasMagic, int InitialMagic, int MagicCost, int MaxMagic, Keyword Keywords, IReadOnlyList<string> RelativeEffects)
	{
		this.Id = Id;
		this.Flip = Flip;
		this.Damage = Damage;
		this.Value1 = Value1;
		this.Value2 = Value2;
		this.Mana = Mana;
		this.Usable = Usable;
		this.HasMagic = HasMagic;
		this.InitialMagic = InitialMagic;
		this.MagicCost = MagicCost;
		this.MaxMagic = MaxMagic;
		this.Keywords = Keywords;
		this.RelativeEffects = RelativeEffects;
	}

	public static IReadOnlyList<DollConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static DollConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		DollConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{DollConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", Flip=" + ConfigDataManager.System_Boolean.ToString(Flip) + ", Damage=" + ((!Damage.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Damage.Value)) + ", Value1=" + ((!Value1.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value1.Value)) + ", Value2=" + ((!Value2.HasValue) ? "null" : ConfigDataManager.System_Int32.ToString(Value2.Value)) + ", Mana=" + ((!Mana.HasValue) ? "null" : ConfigDataManager.LBoL_Base_ManaGroup.ToString(Mana.Value)) + ", Usable=" + ConfigDataManager.System_Boolean.ToString(Usable) + ", HasMagic=" + ConfigDataManager.System_Boolean.ToString(HasMagic) + ", InitialMagic=" + ConfigDataManager.System_Int32.ToString(InitialMagic) + ", MagicCost=" + ConfigDataManager.System_Int32.ToString(MagicCost) + ", MaxMagic=" + ConfigDataManager.System_Int32.ToString(MaxMagic) + ", Keywords=" + Keywords.ToString() + ", RelativeEffects=[" + string.Join(", ", RelativeEffects.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		DollConfig[] array = new DollConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new DollConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((int?)null) : new int?(ConfigDataManager.System_Int32.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((ManaGroup?)null) : new ManaGroup?(ConfigDataManager.LBoL_Base_ManaGroup.ReadFrom(binaryReader)), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), (Keyword)binaryReader.ReadInt64(), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_IdTable = _data.ToDictionary((DollConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/DollConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load DollConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'DollConfig', please reimport config data");
		}
	}
}
