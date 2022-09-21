using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public sealed class EnemyStation : BattleStation
{
	public override StationType Type => StationType.Enemy;

	public override void GenerateRewards()
	{
		GenerateEnemyRewards();
	}

	protected override EnemyGroupEntry GetEnemyGroupEntry()
	{
		return Stage.GetEnemies(this);
	}
}
