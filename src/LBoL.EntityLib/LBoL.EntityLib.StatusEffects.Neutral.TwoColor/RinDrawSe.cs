using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class RinDrawSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardDrawn, OnCardDrawn);
	}

	private IEnumerable<BattleAction> OnCardDrawn(CardEventArgs args)
	{
		if (args.Card.CardType == CardType.Status)
		{
			NotifyActivating();
			yield return new DrawManyCardAction(Level);
		}
	}
}
