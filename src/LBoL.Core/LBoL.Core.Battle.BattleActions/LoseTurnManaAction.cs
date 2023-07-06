using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class LoseTurnManaAction : SimpleEventBattleAction<ManaEventArgs>
{
	public LoseTurnManaAction(ManaGroup value)
	{
		Args = new ManaEventArgs
		{
			Value = value
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.TurnManaLosing);
	}

	protected override void MainPhase()
	{
		Args.Value = Battle.LoseTurnMana(Args.Value);
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.TurnManaLost);
	}
}
