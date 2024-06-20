using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class WuyishiDNASe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnded, OnTurnEnded);
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs args)
	{
		if (!Owner.HasStatusEffect<MoodEnlight>())
		{
			NotifyActivating();
			yield return new DamageAction(Owner, Owner, DamageInfo.Reaction(9999f));
		}
	}
}
