using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class DoremyDuplicate : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) =>
		{
			if (hand != this)
			{
				CardType cardType = hand.CardType;
				return cardType == CardType.Ability || cardType == CardType.Attack;
			}
			return false;
		}).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			Card card = ((SelectHandInteraction)precondition).SelectedCards[0];
			List<Card> list = new List<Card>();
			for (int i = 0; i < Value1; i++)
			{
				list.Add(card.CloneBattleCard());
			}
			yield return new AddCardsToHandAction(list);
		}
	}
}
