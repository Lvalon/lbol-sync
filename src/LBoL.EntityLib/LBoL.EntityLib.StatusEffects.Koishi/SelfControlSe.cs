using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class SelfControlSe : StatusEffect
{
	public ManaGroup Mana => ManaGroup.Anys(1);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.DamageDealt, OnOwnerDamageDealt);
	}

	private IEnumerable<BattleAction> OnOwnerDamageDealt(DamageEventArgs args)
	{
		if (Owner.HasStatusEffect<MindPassion>() && args.DamageInfo.DamageType == DamageType.Attack)
		{
			yield return new CastBlockShieldAction(Owner, Owner, 0, Level, BlockShieldType.Direct, cast: false);
		}
	}
}
