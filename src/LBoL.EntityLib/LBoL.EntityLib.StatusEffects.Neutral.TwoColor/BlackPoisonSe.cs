using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class BlackPoisonSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.DamageDealt, OnDamageDealt);
	}

	private IEnumerable<BattleAction> OnDamageDealt(DamageEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Target.IsAlive)
		{
			DamageInfo damageInfo = args.DamageInfo;
			if (damageInfo.DamageType == DamageType.Attack && damageInfo.Damage > 0f)
			{
				NotifyActivating();
				yield return new ApplyStatusEffectAction<Poison>(args.Target, Level);
			}
		}
	}
}
