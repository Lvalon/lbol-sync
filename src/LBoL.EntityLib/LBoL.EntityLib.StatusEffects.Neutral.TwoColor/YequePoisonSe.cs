using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class YequePoisonSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.DamageDealt, OnDamageDealt);
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
	}

	private IEnumerable<BattleAction> OnDamageDealt(DamageEventArgs args)
	{
		if (args.Target.IsAlive && args.DamageInfo.Damage > 0f && args.DamageInfo.DamageType == DamageType.Attack)
		{
			yield return new ApplyStatusEffectAction<Poison>(args.Target, Level);
		}
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
