using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Black;

public sealed class NextTurnLoseGame : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
		Highlight = true;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarting(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new DamageAction(Owner, Owner, DamageInfo.Reaction(9999f));
			Unit owner = Owner;
			if (owner != null && !owner.IsDead)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
