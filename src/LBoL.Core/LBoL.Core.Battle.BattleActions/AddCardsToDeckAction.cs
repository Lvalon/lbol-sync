using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToDeckAction : SimpleEventBattleAction<CardsEventArgs>
{
	public AddCardsToDeckAction(params Card[] cards)
		: this((IEnumerable<Card>)cards)
	{
	}

	public AddCardsToDeckAction(IEnumerable<Card> cards)
	{
		Args = new CardsEventArgs
		{
			Cards = cards.ToArray()
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.GameRun.DeckCardsAdding);
	}

	protected override void MainPhase()
	{
		Card[] array = Battle.GameRun.InternalAddDeckCards(Args.Cards);
		if (!array.SequenceEqual(Args.Cards))
		{
			Args.Cards = array.ToArray();
			Args.IsModified = true;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.GameRun.DeckCardsAdded);
	}
}
