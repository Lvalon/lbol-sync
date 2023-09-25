using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using YamlDotNet.Serialization;

namespace LBoL.Core.SaveData;

[UsedImplicitly(ImplicitUseTargetFlags.WithMembers)]
public sealed class ProfileSaveData
{
	public string Name;

	public string CreationTimestamp;

	public string SaveTimestamp;

	public string GameVersion;

	public string GameRevision;

	public int Exp;

	public int BluePoint;

	public bool OpeningPlayed;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitDefaults)]
	public bool HasClearBonus;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<string> CardsRevealed = new List<string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<string> ExhibitsRevealed = new List<string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<string> EnemyGroupRevealed = new List<string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public CharacterStatsSaveData[] CharacterStats = Array.Empty<CharacterStatsSaveData>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public GameSettingsSaveData Settings = new GameSettingsSaveData();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public HintStatusSaveData HintStatus = new HintStatusSaveData();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<string> Achievements = new List<string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitDefaults)]
	public int PayMoneyCount;

	[YamlIgnore]
	public GameDifficulty? HighestSuccessDifficulty
	{
		get
		{
			if (!CharacterStats.Empty())
			{
				return CharacterStats.Max((CharacterStatsSaveData c) => c.HighestSuccessDifficulty);
			}
			return null;
		}
	}

	[YamlIgnore]
	public int HighestBluePoint => CharacterStats.Max((CharacterStatsSaveData c) => c.HighestBluePoint);

	[YamlIgnore]
	public int TotalBluePoint => CharacterStats.Sum((CharacterStatsSaveData c) => c.TotalBluePoint) + BluePoint;

	[YamlIgnore]
	public int TotalPlaySeconds => CharacterStats.Sum((CharacterStatsSaveData c) => c.TotalPlaySeconds);

	[YamlIgnore]
	public int PerfectSuccessCount => CharacterStats.Sum((CharacterStatsSaveData c) => c.PerfectSuccessCount);

	[YamlIgnore]
	public int SuccessCount => CharacterStats.Sum((CharacterStatsSaveData c) => c.SuccessCount);

	[YamlIgnore]
	public int FailCount => CharacterStats.Sum((CharacterStatsSaveData c) => c.FailCount);

	[YamlIgnore]
	public int TotalPuzzleCount => CharacterStats.Sum((CharacterStatsSaveData c) => c.PuzzleCount);

	public GameDifficulty? GetHighestDifficulty(string characterId)
	{
		return CharacterStats.FirstOrDefault((CharacterStatsSaveData c) => c.CharacterId == characterId)?.HighestSuccessDifficulty;
	}

	public GameDifficulty? GetHighestPerfectDifficulty(string characterId)
	{
		return CharacterStats.FirstOrDefault((CharacterStatsSaveData c) => c.CharacterId == characterId)?.HighestPerfectSuccessDifficulty;
	}
}
