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
		List<Card> list = new List<Card>();
		Card[] cards = Args.Cards;
		foreach (Card card in cards)
		{
			if (Battle.AddCardToExile(card) == CancelCause.None)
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
		Trigger(Battle.CardsAddedToExile);
	}
}
