using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToExileAction : SimpleEventBattleAction<CardsEventArgs>
{
	public AddCardsType PresentationType { get; }

	public AddCardsToExileAction(params Card[] cards)
		: this(cards, AddCardsType.Normal)
	{
	}

	public AddCardsToExileAction(IEnumerable<Card> cards, AddCardsType presentationType = AddCardsType.Normal)
	{
		Args = new CardsEventArgs
		{
			Cards = cards.ToArray()
		};
		PresentationType = presentationType;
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
