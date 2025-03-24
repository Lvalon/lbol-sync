using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.DebugCards;

[UsedImplicitly]
public sealed class DebugPlaySelectCard : Card
{
	public override Interaction Precondition()
	{
		IEnumerable<Card> cards = from c in Battle.EnumerateAllCardsButPlayingAreas()
			where c != this
			select c;
		return new SelectCardInteraction(0, Value1, cards);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null)
		{
			yield break;
		}
		IReadOnlyList<Card> selectedCards = ((SelectCardInteraction)precondition).SelectedCards;
		if (!selectedCards.Any())
		{
			yield break;
		}
		foreach (Card item in selectedCards)
		{
			if (!Battle.BattleShouldEnd)
			{
				yield return new PlayCardAction(item);
				continue;
			}
			yield break;
		}
	}
}
