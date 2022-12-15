using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class MeilingAbilitySe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatusEffectAdded, OnStatusEffectAdded);
	}

	private IEnumerable<BattleAction> OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		StatusEffect effect = args.Effect;
		if (effect is Firepower || effect is TempFirepower)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, Owner, 0, args.Effect.Level * Level, BlockShieldType.Direct, cast: false);
		}
	}
}
