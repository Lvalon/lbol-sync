using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class LockTurnManaAction : SimpleEventBattleAction<ManaEventArgs>
{
	public LockTurnManaAction(ManaGroup value)
	{
		Args = new ManaEventArgs
		{
			Value = value
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.TurnManaLocking);
	}

	protected override void MainPhase()
	{
		Args.Value = Battle.LockTurnMana(Args.Value);
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.TurnManaLocked);
	}
}
