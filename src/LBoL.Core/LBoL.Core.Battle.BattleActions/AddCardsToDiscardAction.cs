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
		Card[] cards = Args.Cards;
		foreach (Card card in cards)
		{
			Battle.AddCardToDiscard(card);
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.CardsAddedToDiscard);
	}
}
