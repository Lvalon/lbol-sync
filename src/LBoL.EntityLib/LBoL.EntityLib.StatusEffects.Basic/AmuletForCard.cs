using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class AmuletForCard : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		ReactOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		ReactOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		ReactOwnerEvent(Battle.CardsAddedToDrawZone, OnCardsAddedToDrawZone);
	}

	private IEnumerable<BattleAction> OnAddCard(CardsEventArgs args)
	{
		return ExileCard(args.Cards);
	}

	private IEnumerable<BattleAction> OnCardsAddedToDrawZone(CardsAddingToDrawZoneEventArgs args)
	{
		return ExileCard(args.Cards);
	}

	private IEnumerable<BattleAction> ExileCard(IEnumerable<Card> cards)
	{
		List<Card> candidate = cards.Where((Card card) => card.CardType == CardType.Status).ToList();
		if (candidate.Count != 0)
		{
			if (Level < candidate.Count)
			{
				candidate.RemoveRange(Level, candidate.Count - Level);
			}
			NotifyActivating();
			yield return new ExileManyCardAction(candidate);
			Level -= candidate.Count;
			if (Level <= 0)
			{
				yield return new RemoveStatusEffectAction(this);
			}
		}
	}
}
