using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class RhombophyllumSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnTurnEnding);
	}

	private IEnumerable<BattleAction> OnTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return new AddCardsToDiscardAction(Library.CreateCards<Knife>(Level));
		}
	}
}
