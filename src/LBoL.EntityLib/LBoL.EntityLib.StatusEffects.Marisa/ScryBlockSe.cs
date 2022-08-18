using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Marisa;

public sealed class ScryBlockSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.Scrying, (ScryEventArgs args) =>
		{
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				React((LazySequencedReactor)OnScrying);
			}
		});
	}

	private IEnumerable<BattleAction> OnScrying()
	{
		NotifyActivating();
		yield return new CastBlockShieldAction(Battle.Player, Battle.Player, Level, 0, BlockShieldType.Direct);
	}
}
