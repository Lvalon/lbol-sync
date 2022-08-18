using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class EnemyTurnAction : SimpleAction
{
	public EnemyUnit Enemy { get; }

	internal EnemyTurnAction(EnemyUnit enemy)
	{
		Enemy = enemy;
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Flow", () =>
		{
			EnemyUnit enemy = Enemy;
			int turnCounter = enemy.TurnCounter + 1;
			enemy.TurnCounter = turnCounter;
			React(new StartEnemyTurnAction(Enemy));
			React(new Reactor(Enemy.GetActions()), Enemy, ActionCause.EnemyAction);
			React(new EndEnemyTurnAction(Enemy));
		});
	}
}
