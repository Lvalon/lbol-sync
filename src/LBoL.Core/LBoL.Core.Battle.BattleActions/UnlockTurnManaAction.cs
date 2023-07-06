using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class UnlockTurnManaAction : SimpleEventBattleAction<ManaEventArgs>
{
	public UnlockTurnManaAction(ManaGroup value)
	{
		Args = new ManaEventArgs
		{
			Value = value
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.TurnManaUnlocking);
	}

	protected override void MainPhase()
	{
		Args.Value = Battle.UnlockTurnMana(Args.Value);
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.TurnManaUnlocked);
	}
}
