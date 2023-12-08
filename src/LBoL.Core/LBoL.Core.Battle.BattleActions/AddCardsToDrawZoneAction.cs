using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToDrawZoneAction : SimpleEventBattleAction<CardsAddingToDrawZoneEventArgs>
{
	public AddCardsType PresentationType { get; }

	public AddCardsToDrawZoneAction(IEnumerable<Card> cards, DrawZoneTarget target, AddCardsType presentationType = AddCardsType.Normal)
	{
		Args = new CardsAddingToDrawZoneEventArgs
		{
			Cards = cards.ToArray(),
			DrawZoneTarget = target
		};
		PresentationType = presentationType;
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.CardsAddingToDrawZone);
	}

	protected override void MainPhase()
	{
		List<Card> list = new List<Card>();
		foreach (Card item in Args.Cards.Reverse())
		{
			if (Battle.AddCardToDrawZone(item, Args.DrawZoneTarget) == CancelCause.None)
			{
				list.Add(item);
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
		Trigger(Battle.CardsAddedToDrawZone);
	}
}
