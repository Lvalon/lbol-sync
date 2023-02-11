using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class EnemyMoveAction : SimpleAction
{
	public EnemyUnit Enemy { get; }

	public string MoveName { get; }

	public bool CloseMoveName { get; }

	public EnemyMoveAction(EnemyUnit enemy, string moveName, bool closeMoveName = true)
	{
		Enemy = enemy;
		MoveName = moveName;
		CloseMoveName = closeMoveName;
	}
}
