using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

public sealed class AutoKnifeSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (item is Knife)
			{
				item.IsAutoExile = true;
			}
		}
		HandleOwnerEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleOwnerEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
	}

	private void OnAddCard(CardsEventArgs args)
	{
		Card[] cards = args.Cards;
		foreach (Card card in cards)
		{
			if (card is Knife)
			{
				card.IsAutoExile = true;
			}
		}
	}

	private void OnAddCardToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		Card[] cards = args.Cards;
		foreach (Card card in cards)
		{
			if (card is Knife)
			{
				card.IsAutoExile = true;
			}
		}
	}
}
