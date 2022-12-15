using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class DropToKnife : Card
{
	private List<Card> allHand;

	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count <= Value1)
		{
			allHand = list;
		}
		if (list.Count <= Value1)
		{
			return null;
		}
		return new SelectHandInteraction(Value1, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int drop = 0;
		if (precondition != null)
		{
			IReadOnlyList<Card> selectedCards = ((SelectHandInteraction)precondition).SelectedCards;
			if (selectedCards != null)
			{
				drop = selectedCards.Count;
				yield return new DiscardManyAction(selectedCards);
			}
		}
		else if (allHand.Count > 0)
		{
			drop = allHand.Count;
			yield return new DiscardManyAction(allHand);
			allHand = null;
		}
		if (drop > 0)
		{
			yield return new AddCardsToHandAction(Library.CreateCards<Knife>(drop));
		}
	}
}
