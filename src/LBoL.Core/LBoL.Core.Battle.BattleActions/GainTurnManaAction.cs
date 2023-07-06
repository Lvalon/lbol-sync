using System;
using LBoL.Base;

namespace LBoL.Core.Battle.BattleActions;

public class GainTurnManaAction : SimpleEventBattleAction<ManaEventArgs>
{
	public GainTurnManaAction(ManaGroup value)
	{
		if (value.Any > 0)
		{
			throw new InvalidOperationException("Cant gain extra turn mana with color: Any.");
		}
		Args = new ManaEventArgs
		{
			Value = value
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.TurnManaGaining);
	}

	protected override void MainPhase()
	{
		Args.Value = Battle.GainTurnMana(Args.Value);
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.TurnManaGained);
	}
}
