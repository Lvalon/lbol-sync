using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.StatusEffects.Neutral.Black;

public sealed class GrimoireStudySe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new AddCardsToHandAction(Library.CreateCards<PManaCard>(1));
		}
	}
}
