using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class TiangouOrderSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f)
		{
			yield return new CastBlockShieldAction(Battle.Player, Battle.Player, Level, 0, BlockShieldType.Direct, cast: false);
		}
	}
}
