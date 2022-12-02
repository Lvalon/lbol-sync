using System.Linq;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class KaguyaTreeSeeSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		foreach (Card item in from c in Battle.EnumerateAllCards()
			where c.IsExile
			select c)
		{
			item.IsExile = false;
		}
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnCardsAddedToDrawZone);
	}

	private void OnCardsAddedToDrawZone(CardsAddingToDrawZoneEventArgs args)
	{
		Card[] cards = args.Cards;
		foreach (Card card in cards)
		{
			if (card.IsExile)
			{
				card.IsExile = false;
			}
		}
	}

	private void OnAddCard(CardsEventArgs args)
	{
		Card[] cards = args.Cards;
		foreach (Card card in cards)
		{
			if (card.IsExile)
			{
				card.IsExile = false;
			}
		}
	}
}
