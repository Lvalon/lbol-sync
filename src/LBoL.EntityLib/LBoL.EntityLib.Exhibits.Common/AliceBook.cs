using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(WeighterType = typeof(AliceBookWeighter))]
public sealed class AliceBook : Exhibit
{
	private class AliceBookWeighter : IExhibitWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return gameRun.BaseDeck.Any((Card card) => card.HasKicker) ? 1 : 0;
		}
	}

	protected override void OnEnterBattle()
	{
		SetMana(Battle.EnumerateAllCards());
		HandleBattleEvent(Battle.CardsAddedToDiscard, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToHand, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToExile, OnAddCard);
		HandleBattleEvent(Battle.CardsAddedToDrawZone, OnAddCardToDraw);
	}

	private void OnAddCard(CardsEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void OnAddCardToDraw(CardsAddingToDrawZoneEventArgs args)
	{
		SetMana(args.Cards);
	}

	private void SetMana(IEnumerable<Card> cards)
	{
		bool flag = true;
		foreach (Card card in cards)
		{
			if (card.HasKicker)
			{
				if (flag)
				{
					NotifyActivating();
					flag = false;
				}
				card.KickerDelta -= Mana;
			}
		}
	}

	protected override void OnLeaveBattle()
	{
		foreach (Card item in Battle.EnumerateAllCards())
		{
			if (item.HasKicker)
			{
				item.KickerDelta += Mana;
			}
		}
	}
}
