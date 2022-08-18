using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public abstract class BattleStation : Station
{
	public EnemyGroupEntry EnemyGroupEntry { get; set; }

	public EnemyGroup EnemyGroup { get; private set; }

	protected BattleStation()
	{
		Status = StationStatus.Battle;
	}

	public abstract EnemyGroupEntry GetEnemyGroupEntry();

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
}
