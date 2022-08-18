namespace LBoL.Core.Battle.BattleActions;

public class EndAllEnemyTurnAction : SimpleEventBattleAction<GameEventArgs>
{
	internal EndAllEnemyTurnAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.AllEnemyTurnEnding);
	}

	protected override void MainPhase()
	{
		Battle.EndAllEnemyTurn();
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.AllEnemyTurnEnded);
	}
}
