using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class SpecialResolveAction : EventBattleAction<CardEventArgs>
{
	public SpecialResolveAction(Card card)
	{
		Args = new CardEventArgs
		{
			Card = card
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("SpecialResolved", Args, Battle.SpecialResolved);
	}
}
