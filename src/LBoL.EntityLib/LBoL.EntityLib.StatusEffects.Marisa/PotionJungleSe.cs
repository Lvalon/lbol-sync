using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Marisa;

namespace LBoL.EntityLib.StatusEffects.Marisa;

public sealed class PotionJungleSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return new AddCardsToDiscardAction(Library.CreateCards<Potion>(Level));
		}
	}
}
