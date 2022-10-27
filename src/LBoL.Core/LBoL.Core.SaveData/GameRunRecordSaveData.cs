using YamlDotNet.Serialization;

namespace LBoL.Core.SaveData;

public sealed class GameRunRecordSaveData
{
	public int TotalSeconds;

	public string SaveTimestamp;

	public string Player;

	public string Us;

	public GameMode Mode;

	public GameDifficulty Difficulty;

	public PuzzleFlag Puzzles;

	public ulong Seed;

	public GameResultType ResultType;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string FailingEnemyGroup;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitNull)]
	public string FailingAdventure;

	public StageRecord[] Stages;

	public int MaxHp;

	public int TotalMoney;

	public string BaseMana;

	public CardRecordSaveData[] Cards;

	public string[] Exhibits;

	public string[] JadeBoxes;

	public int BluePoint;
}
