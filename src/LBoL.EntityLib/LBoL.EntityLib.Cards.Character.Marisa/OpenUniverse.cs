using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class OpenUniverse : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.DrawZone.Where((Card card) => card.CardType != CardType.Tool && card.CardType != CardType.Misfortune && card.CardType != CardType.Status).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null)
		{
			yield break;
		}
		Card card = ((SelectCardInteraction)precondition).SelectedCards[0];
		if (card != null)
		{
			List<Card> cards = new List<Card>();
			for (int i = 0; i < 2; i++)
			{
				Card card2 = card.CloneBattleCard();
				card2.SetTurnCost(Mana);
				card2.IsExile = true;
				cards.Add(card2);
			}
			yield return new RemoveCardAction(card);
			yield return new AddCardsToHandAction(cards);
		}
	}
}
