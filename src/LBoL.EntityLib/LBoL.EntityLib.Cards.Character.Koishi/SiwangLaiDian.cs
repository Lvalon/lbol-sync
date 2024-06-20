using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class SiwangLaiDian : Card
{
	private Card oneTargetHand;

	public override Interaction Precondition()
	{
		List<Card> list = new List<Card>();
		list = ((!IsUpgraded) ? Battle.HandZone.Where((Card hand) => hand != this && !hand.IsCopy && hand.CardType == CardType.Attack).ToList() : Battle.HandZone.Where((Card hand) => hand != this && !hand.IsCopy).ToList());
		if (list.Count == 0)
		{
			return null;
		}
		if (list.Count == 1)
		{
			oneTargetHand = list[0];
		}
		if (list.Count <= 1)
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
			if (card == null)
			{
				yield break;
			}
			List<Card> list = new List<Card>();
			for (int i = 0; i < Value1; i++)
			{
				Card card2 = card.CloneBattleCard();
				if (card.IsBasic)
				{
					card2.IsReplenish = true;
				}
				list.Add(card2);
			}
			yield return new AddCardsToDrawZoneAction(list, DrawZoneTarget.Top);
			yield return new ExileCardAction(card);
		}
		else
		{
			if (oneTargetHand == null)
			{
				yield break;
			}
			List<Card> cards = new List<Card>();
			for (int j = 0; j < Value1; j++)
			{
				Card card3 = oneTargetHand.CloneBattleCard();
				if (oneTargetHand.IsBasic)
				{
					card3.IsReplenish = true;
				}
			}
			yield return new AddCardsToDrawZoneAction(cards, DrawZoneTarget.Top);
			yield return new ExileCardAction(oneTargetHand);
			oneTargetHand = null;
		}
	}
}
