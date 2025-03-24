using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Black;

public sealed class UseCardToLoseGame : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (!Battle.BattleShouldEnd && args.Card != SourceCard)
		{
			Count--;
			if (Count == 1)
			{
				Highlight = true;
			}
			NotifyChanged();
			if (Count <= 0)
			{
				NotifyActivating();
				yield return new DamageAction(Owner, Owner, DamageInfo.Reaction(9999f));
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
