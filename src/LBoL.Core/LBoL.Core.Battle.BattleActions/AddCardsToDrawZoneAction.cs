using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class AddCardsToDrawZoneAction : SimpleEventBattleAction<CardsAddingToDrawZoneEventArgs>
{
	public AddCardsToDrawZoneAction(IEnumerable<Card> cards, DrawZoneTarget target)
	{
		Args = new CardsAddingToDrawZoneEventArgs
		{
			Cards = cards.ToArray(),
			DrawZoneTarget = target
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.CardsAddingToDrawZone);
	}

	protected override void MainPhase()
	{
		foreach (Card item in Args.Cards.Reverse())
		{
			Battle.AddCardToDrawZone(item, Args.DrawZoneTarget);
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.CardsAddedToDrawZone);
	}
}
