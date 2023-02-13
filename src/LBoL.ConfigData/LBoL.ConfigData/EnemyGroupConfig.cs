using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class EnemyGroupConfig
{
	private static EnemyGroupConfig[] _data = Array.Empty<EnemyGroupConfig>();

	private static Dictionary<string, EnemyGroupConfig> _IdTable = _data.ToDictionary((EnemyGroupConfig elem) => elem.Id);

	public string Id { get; private set; }

	public string Name { get; private set; }

	public string FormationName { get; private set; }

	public IReadOnlyList<string> Enemies { get; private set; }

	public EnemyType EnemyType { get; private set; }

	public float DebutTime { get; private set; }

	public bool RollBossExhibit { get; private set; }

	public Vector2 PlayerRoot { get; private set; }

	public string PreBattleDialogName { get; private set; }

	public string PostBattleDialogName { get; private set; }

	private EnemyGroupConfig(string Id, string Name, string FormationName, IReadOnlyList<string> Enemies, EnemyType EnemyType, float DebutTime, bool RollBossExhibit, Vector2 PlayerRoot, string PreBattleDialogName, string PostBattleDialogName)
	{
		this.Id = Id;
		this.Name = Name;
		this.FormationName = FormationName;
		this.Enemies = Enemies;
		this.EnemyType = EnemyType;
		this.DebutTime = DebutTime;
		this.RollBossExhibit = RollBossExhibit;
		this.PlayerRoot = PlayerRoot;
		this.PreBattleDialogName = PreBattleDialogName;
		this.PostBattleDialogName = PostBattleDialogName;
	}

	public static IReadOnlyList<EnemyGroupConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static EnemyGroupConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		EnemyGroupConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{EnemyGroupConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", Name=" + ConfigDataManager.System_String.ToString(Name) + ", FormationName=" + ConfigDataManager.System_String.ToString(FormationName) + ", Enemies=[" + string.Join(", ", Enemies.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], EnemyType=" + EnemyType.ToString() + ", DebutTime=" + ConfigDataManager.System_Single.ToString(DebutTime) + ", RollBossExhibit=" + ConfigDataManager.System_Boolean.ToString(RollBossExhibit) + ", PlayerRoot=" + ConfigDataManager.UnityEngine_Vector2.ToString(PlayerRoot) + ", PreBattleDialogName=" + ConfigDataManager.System_String.ToString(PreBattleDialogName) + ", PostBattleDialogName=" + ConfigDataManager.System_String.ToString(PostBattleDialogName) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		EnemyGroupConfig[] array = new EnemyGroupConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new EnemyGroupConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), (EnemyType)binaryReader.ReadInt32(), ConfigDataManager.System_Single.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((EnemyGroupConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/EnemyGroupConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load EnemyGroupConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'EnemyGroupConfig', please reimport config data");
		}
	}
}
