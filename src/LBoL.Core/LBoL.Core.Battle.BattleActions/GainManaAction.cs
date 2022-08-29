using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class GainManaAction : SimpleEventBattleAction<ManaEventArgs>
{
	public GainManaAction(ManaGroup value)
	{
		Args = new ManaEventArgs
		{
			Value = value
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.ManaGaining);
	}

	protected override void MainPhase()
	{
		Args.Value = Battle.GainMana(Args.Value);
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.ManaGained);
	}
}
