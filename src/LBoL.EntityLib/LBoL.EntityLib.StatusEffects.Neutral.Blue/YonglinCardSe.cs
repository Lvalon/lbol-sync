using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Blue;

public sealed class YonglinCardSe : StatusEffect
{
	[UsedImplicitly]
	public ManaGroup Mana
	{
		get
		{
			if (Limit != 1)
			{
				return ManaGroup.Anys(2);
			}
			return ManaGroup.Anys(1);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.TurnCardHistory.Count > 1)
		{
			yield break;
		}
		Card card = args.Card;
		if (card == SourceCard)
		{
			yield break;
		}
		CardType cardType = card.CardType;
		if (cardType != CardType.Misfortune && cardType != CardType.Status && cardType != CardType.Tool)
		{
			NotifyActivating();
			List<Card> list = new List<Card>();
			for (int i = 0; i < Level; i++)
			{
				Card card2 = card.CloneBattleCard();
				card2.SetTurnCost(Mana);
				card2.IsExile = true;
				card2.IsEthereal = true;
				list.Add(card2);
			}
			yield return new AddCardsToHandAction(list);
		}
	}
}
