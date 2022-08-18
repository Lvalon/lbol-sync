using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public class EnemyStation : BattleStation
{
	public override StationType Type => StationType.Enemy;

	public override void GenerateRewards()
	{
		GenerateEnemyRewards();
	}

	public override EnemyGroupEntry GetEnemyGroupEntry()
	{
		return Stage.GetEnemies(this);
	}
}
