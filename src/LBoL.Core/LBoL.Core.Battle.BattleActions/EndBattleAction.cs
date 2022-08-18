namespace LBoL.Core.Battle.BattleActions;

public class EndBattleAction : SimpleEventBattleAction<GameEventArgs>
{
	internal EndBattleAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.BattleEnding);
	}

	protected override void MainPhase()
	{
		Battle.EndBattle();
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.BattleEnded);
	}
}
