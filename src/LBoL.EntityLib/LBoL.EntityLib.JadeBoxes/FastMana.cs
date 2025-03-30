using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class FastMana : JadeBox
{
	public ManaGroup AuraMana { get; set; }

	protected override void OnEnterBattle()
	{
		AuraMana = ManaGroup.Anys(-1);
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.AuraCost += AuraMana;
		}
		HandleBattleEvent(Battle.Player.TurnStarting, OnPlayerTurnStarting);
		HandleBattleEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		HandleBattleEvent(Battle.CardTransformed, OnCardTransformed);
	}

	private void OnPlayerTurnStarting(UnitEventArgs args)
	{
		int turnCounter = Battle.Player.TurnCounter;
		if (turnCounter <= 1 || (turnCounter - 1) % Value1 != 0)
		{
			return;
		}
		AuraMana += ManaGroup.Anys(1);
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.AuraCost += ManaGroup.Anys(1);
		}
	}

	private void OnAddCard(CardsEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void OnAddCardToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void OnCardTransformed(CardTransformEventArgs args)
	{
		SetMana(args.DestinationCard);
	}

	private void SetMana(Card card)
	{
		card.AuraCost += AuraMana;
	}

	private void SetMana(IEnumerable<Card> cards)
	{
		foreach (Card card in cards)
		{
			card.AuraCost += AuraMana;
		}
	}
}
