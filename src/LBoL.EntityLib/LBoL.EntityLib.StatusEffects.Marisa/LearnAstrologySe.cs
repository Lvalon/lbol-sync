using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.StatusEffects.Marisa;

public sealed class LearnAstrologySe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			List<Astrology> list = Battle.HandZone.OfType<Astrology>().ToList();
			if (list.Count < Level)
			{
				NotifyActivating();
				yield return new AddCardsToHandAction(Library.CreateCards<Astrology>(Level - list.Count));
			}
		}
	}
}
