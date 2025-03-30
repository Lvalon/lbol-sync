using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ZhanshuDaoliqi : Exhibit
{
	protected override void OnEnterBattle()
	{
		SetMana(Battle.EnumerateAllCards());
		HandleBattleEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
		HandleBattleEvent(Battle.CardTransformed, OnCardTransformed);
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
		if (card.CardType == CardType.Skill)
		{
			NotifyActivating();
			card.AuraCost -= Mana;
		}
	}

	private void SetMana(IEnumerable<Card> cards)
	{
		bool flag = true;
		foreach (Card card in cards)
		{
			if (card.CardType == CardType.Skill)
			{
				if (flag)
				{
					NotifyActivating();
					flag = false;
				}
				card.AuraCost -= Mana;
			}
		}
	}

	protected override void OnLeaveBattle()
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (item.CardType == CardType.Skill)
			{
				item.AuraCost += Mana;
			}
		}
	}
}
