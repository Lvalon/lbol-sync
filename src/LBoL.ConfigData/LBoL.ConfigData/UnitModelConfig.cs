using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class UnitModelConfig
{
	private static UnitModelConfig[] _data = Array.Empty<UnitModelConfig>();

	private static Dictionary<string, UnitModelConfig> _NameTable = _data.ToDictionary((UnitModelConfig elem) => elem.Name);

	public string Name { get; private set; }

	public int Type { get; private set; }

	public string EffectName { get; private set; }

	public Vector2 Offset { get; private set; }

	public bool Flip { get; private set; }

	public int DieLargeExplode { get; private set; }

	public Vector2 Box { get; private set; }

	public float Shield { get; private set; }

	public float Block { get; private set; }

	public Vector2 Hp { get; private set; }

	public float HpLength { get; private set; }

	public Vector2 Info { get; private set; }

	public Vector2 Select { get; private set; }

	public IReadOnlyList<float> ShootStartTime { get; private set; }

	public IReadOnlyList<Vector2> ShootPoint { get; private set; }

	public IReadOnlyList<Vector2> ShooterPoint { get; private set; }

	public Vector2 Hit { get; private set; }

	public float HitRep { get; private set; }

	public float GuardRep { get; private set; }

	public Vector2 Chat { get; private set; }

	public Vector2 ChatPortraitXY { get; private set; }

	public Vector2 ChatPortraitWH { get; private set; }

	public bool HasSpellPortrait { get; private set; }

	public Vector2 SpellPosition { get; private set; }

	public float SpellScale { get; private set; }

	public IReadOnlyList<Color32> SpellColor { get; private set; }

	private UnitModelConfig(string Name, int Type, string EffectName, Vector2 Offset, bool Flip, int DieLargeExplode, Vector2 Box, float Shield, float Block, Vector2 Hp, float HpLength, Vector2 Info, Vector2 Select, IReadOnlyList<float> ShootStartTime, IReadOnlyList<Vector2> ShootPoint, IReadOnlyList<Vector2> ShooterPoint, Vector2 Hit, float HitRep, float GuardRep, Vector2 Chat, Vector2 ChatPortraitXY, Vector2 ChatPortraitWH, bool HasSpellPortrait, Vector2 SpellPosition, float SpellScale, IReadOnlyList<Color32> SpellColor)
	{
		this.Name = Name;
		this.Type = Type;
		this.EffectName = EffectName;
		this.Offset = Offset;
		this.Flip = Flip;
		this.DieLargeExplode = DieLargeExplode;
		this.Box = Box;
		this.Shield = Shield;
		this.Block = Block;
		this.Hp = Hp;
		this.HpLength = HpLength;
		this.Info = Info;
		this.Select = Select;
		this.ShootStartTime = ShootStartTime;
		this.ShootPoint = ShootPoint;
		this.ShooterPoint = ShooterPoint;
		this.Hit = Hit;
		this.HitRep = HitRep;
		this.GuardRep = GuardRep;
		this.Chat = Chat;
		this.ChatPortraitXY = ChatPortraitXY;
		this.ChatPortraitWH = ChatPortraitWH;
		this.HasSpellPortrait = HasSpellPortrait;
		this.SpellPosition = SpellPosition;
		this.SpellScale = SpellScale;
		this.SpellColor = SpellColor;
	}

	public static IReadOnlyList<UnitModelConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static UnitModelConfig FromName(string Name)
	{
		ConfigDataManager.Initialize();
		UnitModelConfig value;
		return (!_NameTable.TryGetValue(Name, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{UnitModelConfig Name=" + ConfigDataManager.System_String.ToString(Name) + ", Type=" + ConfigDataManager.System_Int32.ToString(Type) + ", EffectName=" + ConfigDataManager.System_String.ToString(EffectName) + ", Offset=" + ConfigDataManager.UnityEngine_Vector2.ToString(Offset) + ", Flip=" + ConfigDataManager.System_Boolean.ToString(Flip) + ", DieLargeExplode=" + ConfigDataManager.System_Int32.ToString(DieLargeExplode) + ", Box=" + ConfigDataManager.UnityEngine_Vector2.ToString(Box) + ", Shield=" + ConfigDataManager.System_Single.ToString(Shield) + ", Block=" + ConfigDataManager.System_Single.ToString(Block) + ", Hp=" + ConfigDataManager.UnityEngine_Vector2.ToString(Hp) + ", HpLength=" + ConfigDataManager.System_Single.ToString(HpLength) + ", Info=" + ConfigDataManager.UnityEngine_Vector2.ToString(Info) + ", Select=" + ConfigDataManager.UnityEngine_Vector2.ToString(Select) + ", ShootStartTime=[" + string.Join(", ", ShootStartTime.Select((float v1) => ConfigDataManager.System_Single.ToString(v1))) + "], ShootPoint=[" + string.Join(", ", ShootPoint.Select((Vector2 v2) => ConfigDataManager.UnityEngine_Vector2.ToString(v2))) + "], ShooterPoint=[" + string.Join(", ", ShooterPoint.Select((Vector2 v2) => ConfigDataManager.UnityEngine_Vector2.ToString(v2))) + "], Hit=" + ConfigDataManager.UnityEngine_Vector2.ToString(Hit) + ", HitRep=" + ConfigDataManager.System_Single.ToString(HitRep) + ", GuardRep=" + ConfigDataManager.System_Single.ToString(GuardRep) + ", Chat=" + ConfigDataManager.UnityEngine_Vector2.ToString(Chat) + ", ChatPortraitXY=" + ConfigDataManager.UnityEngine_Vector2.ToString(ChatPortraitXY) + ", ChatPortraitWH=" + ConfigDataManager.UnityEngine_Vector2.ToString(ChatPortraitWH) + ", HasSpellPortrait=" + ConfigDataManager.System_Boolean.ToString(HasSpellPortrait) + ", SpellPosition=" + ConfigDataManager.UnityEngine_Vector2.ToString(SpellPosition) + ", SpellScale=" + ConfigDataManager.System_Single.ToString(SpellScale) + ", SpellColor=[" + string.Join(", ", SpellColor.Select((Color32 v2) => ConfigDataManager.UnityEngine_Color32.ToString(v2))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		UnitModelConfig[] array = new UnitModelConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new UnitModelConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_Single.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r2) => ConfigDataManager.UnityEngine_Vector2.ReadFrom(r2)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r2) => ConfigDataManager.UnityEngine_Vector2.ReadFrom(r2)), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r2) => ConfigDataManager.UnityEngine_Color32.ReadFrom(r2)));
		}
		_data = array;
		_NameTable = _data.ToDictionary((UnitModelConfig elem) => elem.Name);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/UnitModelConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load UnitModelConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'UnitModelConfig', please reimport config data");
		}
	}
}
