using LBoL.Core.SaveData;
using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public abstract class BattleStation : Station
{
	public EnemyGroupEntry EnemyGroupEntry { get; internal set; }

	public EnemyGroup EnemyGroup { get; private set; }

	protected BattleStation()
	{
		Status = StationStatus.Battle;
	}

	protected abstract EnemyGroupEntry GetEnemyGroupEntry();

	public virtual void GenerateRewards()
	{
	}

	protected internal override void OnEnter()
	{
		if (EnemyGroupEntry == null)
		{
			EnemyGroupEntry enemyGroupEntry = (EnemyGroupEntry = GetEnemyGroupEntry());
		}
		EnemyGroup = EnemyGroupEntry.Generate(GameRun);
	}

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = Type,
			EnemyGroup = EnemyGroupEntry.Id,
			RewardsReplaceWithMoney = RewardsReplaceWithMoney
		};
	}
}
