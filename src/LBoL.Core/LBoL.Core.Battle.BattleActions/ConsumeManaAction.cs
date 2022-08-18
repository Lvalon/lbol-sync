using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class ConsumeManaAction : SimpleEventBattleAction<ManaEventArgs>
{
	public ConsumeManaAction(ManaGroup group)
	{
		Args = new ManaEventArgs
		{
			Value = group
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.ManaConsuming);
	}

	protected override void MainPhase()
	{
		Battle.ConsumeMana(Args.Value);
		Args.CanCancel = false;
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.ManaConsumed);
	}
}
