using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FreezeToIce : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> cards = ((SelectHandInteraction)precondition).SelectedCards;
			if (cards.Count > 0)
			{
				yield return new ExileManyCardAction(cards);
				yield return new AddCardsToHandAction(Library.CreateCards<Ice>(cards.Count));
			}
		}
	}
}
