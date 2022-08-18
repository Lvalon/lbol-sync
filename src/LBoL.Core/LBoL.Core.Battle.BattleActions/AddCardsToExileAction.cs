using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToExileAction : SimpleEventBattleAction<CardsEventArgs>
{
	public AddCardsToExileAction(params Card[] cards)
		: this((IEnumerable<Card>)cards)
	{
	}

	public AddCardsToExileAction(IEnumerable<Card> cards)
	{
		Args = new CardsEventArgs
		{
			Cards = cards.ToArray()
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.CardsAddingToExile);
	}

	protected override void MainPhase()
	{
		Card[] cards = Args.Cards;
		foreach (Card card in cards)
		{
			Battle.AddCardToExile(card);
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.CardsAddedToExile);
	}
}
