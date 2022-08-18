using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public class EliteEnemyStation : BattleStation
{
	public override StationType Type => StationType.EliteEnemy;

	public override void GenerateRewards()
	{
		GenerateEliteEnemyRewards();
	}

	public override EnemyGroupEntry GetEnemyGroupEntry()
	{
		return Stage.GetEliteEnemies(this);
	}
}
