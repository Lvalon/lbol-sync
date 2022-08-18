using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToHandAction : SimpleEventBattleAction<CardsEventArgs>
{
	public AddCardsToHandAction(params Card[] cards)
		: this((IEnumerable<Card>)cards)
	{
	}

	public AddCardsToHandAction(IEnumerable<Card> cards)
	{
		Args = new CardsEventArgs
		{
			Cards = cards.ToArray()
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.CardsAddingToHand);
	}

	protected override void MainPhase()
	{
		Card[] array = Args.Cards.Where((Card card) => Battle.AddCardToHand(card)).ToArray();
		if (!array.SequenceEqual(Args.Cards))
		{
			Args.Cards = array;
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.CardsAddedToHand);
	}
}
