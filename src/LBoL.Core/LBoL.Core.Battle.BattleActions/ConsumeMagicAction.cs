using System.Collections.Generic;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public sealed class ConsumeMagicAction : EventBattleAction<DollMagicArgs>
{
	public ConsumeMagicAction(Doll doll)
	{
		Args = new DollMagicArgs
		{
			Doll = doll,
			Magic = doll.MagicCost,
			CanCancel = false
		};
	}

	public ConsumeMagicAction(Doll doll, int magic)
	{
		Args = new DollMagicArgs
		{
			Doll = doll,
			Magic = magic,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Main", () =>
		{
			Args.Doll.ConsumeMagic(Args.Magic);
		}, hasViewer: true);
	}
}
