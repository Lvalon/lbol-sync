using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class NoRareCard : JadeBox
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardDrawn, OnCardDrawn);
		ReactBattleEvent(Battle.CardsAddedToHand, OnCardAdded);
	}

	private IEnumerable<BattleAction> OnCardDrawn(CardEventArgs args)
	{
		Card card = args.Card;
		if (card.Config.Rarity == Rarity.Rare)
		{
			yield return new ExileCardAction(card);
			yield return new DrawCardAction();
			yield return new GainManaAction(Mana);
		}
	}

	private IEnumerable<BattleAction> OnCardAdded(CardsEventArgs args)
	{
		Card[] cards = args.Cards;
		Card[] array = cards;
		foreach (Card card in array)
		{
			if (card.Config.Rarity == Rarity.Rare)
			{
				yield return new ExileCardAction(card);
				yield return new DrawCardAction();
				yield return new GainManaAction(Mana);
			}
		}
	}
}
