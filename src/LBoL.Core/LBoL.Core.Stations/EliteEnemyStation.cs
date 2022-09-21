using LBoL.Core.Units;

namespace LBoL.Core.Stations;

public sealed class EliteEnemyStation : BattleStation
{
	public override StationType Type => StationType.EliteEnemy;

	public override void GenerateRewards()
	{
		GenerateEliteEnemyRewards();
	}

	protected override EnemyGroupEntry GetEnemyGroupEntry()
	{
		return Stage.GetEliteEnemies(this);
	}
}
