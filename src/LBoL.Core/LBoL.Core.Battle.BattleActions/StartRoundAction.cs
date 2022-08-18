namespace LBoL.Core.Battle.BattleActions;

public class StartRoundAction : SimpleEventBattleAction<GameEventArgs>
{
	internal StartRoundAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.RoundStarting);
	}

	protected override void MainPhase()
	{
		Battle.StartRound();
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.RoundStarted);
	}
}
