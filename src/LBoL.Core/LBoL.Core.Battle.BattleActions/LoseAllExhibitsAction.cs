namespace LBoL.Core.Battle.BattleActions;

public sealed class LoseAllExhibitsAction : SimpleEventBattleAction<ExhibitsEventArgs>
{
	public LoseAllExhibitsAction()
	{
		Args = new ExhibitsEventArgs
		{
			CanCancel = false
		};
	}

	protected override void MainPhase()
	{
		Args.Exhibits = Battle.LoseAllExhibits();
	}
}
