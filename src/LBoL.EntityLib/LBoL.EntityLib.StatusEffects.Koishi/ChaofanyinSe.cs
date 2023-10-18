using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class ChaofanyinSe : StatusEffect
{
	public ManaGroup Mana => ManaGroup.Anys(0);

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (args.Card.IsInstinct && !args.Card.PlayInTriggered && !args.Card.IsCopy)
		{
			List<Card> list = new List<Card>();
			for (int i = 0; i < Level; i++)
			{
				Card card = args.Card.Clone();
				card.SetTurnCost(Mana);
				card.IsCopy = true;
				list.Add(card);
			}
			yield return new AddCardsToHandAction(list);
		}
	}
}
