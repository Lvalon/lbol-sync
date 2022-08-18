namespace LBoL.Core.Battle.BattleActions;

public class EndRoundAction : SimpleEventBattleAction<GameEventArgs>
{
	internal EndRoundAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.RoundEnding);
	}

	protected override void MainPhase()
	{
		Battle.EndRound();
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.RoundEnded);
	}
}
