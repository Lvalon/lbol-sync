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
public sealed class ExilePotion : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.DrawZone.Where((Card card) =>
		{
			CardType cardType = card.CardType;
			return cardType == CardType.Misfortune || cardType == CardType.Status;
		}).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(0, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> cards = ((SelectCardInteraction)precondition).SelectedCards;
			if (cards.Count > 0)
			{
				yield return new ExileManyCardAction(cards);
				yield return new AddCardsToDiscardAction(Library.CreateCards<Potion>(cards.Count));
			}
		}
	}
}
