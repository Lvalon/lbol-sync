namespace LBoL.Core.Battle.BattleActions;

public class EnemyRoundAction : SimpleEventBattleAction<GameEventArgs>
{
	internal EnemyRoundAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.EnemyRoundStarting);
	}

	protected override void MainPhase()
	{
		Battle.EnemyRound();
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.EnemyRoundStarted);
	}
}
