using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToDiscardAction : SimpleEventBattleAction<CardsEventArgs>
{
	public AddCardsToDiscardAction(params Card[] cards)
		: this((IEnumerable<Card>)cards)
	{
	}

	public AddCardsToDiscardAction(IEnumerable<Card> cards)
	{
		Args = new CardsEventArgs
		{
			Cards = cards.ToArray()
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.CardsAddingToDiscard);
	}

	protected override void MainPhase()
	{
		List<Card> list = new List<Card>();
		Card[] cards = Args.Cards;
		foreach (Card card in cards)
		{
			if (Battle.AddCardToDiscard(card) == CancelCause.None)
			{
				list.Add(card);
			}
		}
		if (!list.SequenceEqual(Args.Cards))
		{
			Args.Cards = list.ToArray();
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.CardsAddedToDiscard);
	}
}
