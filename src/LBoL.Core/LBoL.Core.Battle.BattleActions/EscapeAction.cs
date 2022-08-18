using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class EscapeAction : SimpleEventBattleAction<UnitEventArgs>
{
	public EscapeAction(Unit unit)
	{
		Args = new UnitEventArgs
		{
			Unit = unit,
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Args.Unit.Escaping);
	}

	protected override void MainPhase()
	{
		Battle.Escape(Args.Unit);
	}

	protected override void PostEventPhase()
	{
		Trigger(Args.Unit.Escaped);
		Trigger(Battle.EnemyEscaped);
	}
}
