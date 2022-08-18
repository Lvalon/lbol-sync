using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class EnemyMoveAction : SimpleAction
{
	public EnemyUnit Enemy { get; }

	public string MoveName { get; }

	public EnemyMoveAction(EnemyUnit enemy, string moveName)
	{
		Enemy = enemy;
		MoveName = moveName;
	}
}
