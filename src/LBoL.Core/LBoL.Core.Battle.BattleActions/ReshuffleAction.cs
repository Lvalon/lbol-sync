namespace LBoL.Core.Battle.BattleActions;

public sealed class ReshuffleAction : SimpleEventBattleAction<GameEventArgs>
{
	public ReshuffleAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.Reshuffling);
	}

	protected override void MainPhase()
	{
		Battle.Reshuffle();
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.Reshuffled);
	}
}
