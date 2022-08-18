namespace LBoL.Core.Battle.BattleActions;

public sealed class StartAllEnemyTurnAction : SimpleEventBattleAction<GameEventArgs>
{
	internal StartAllEnemyTurnAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.AllEnemyTurnStarting);
	}

	protected override void MainPhase()
	{
		Battle.StartAllEnemyTurn();
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.AllEnemyTurnStarted);
	}
}
