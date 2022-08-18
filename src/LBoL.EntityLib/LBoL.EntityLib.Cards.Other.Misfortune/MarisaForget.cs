using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

[UsedImplicitly]
public sealed class MarisaForget : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand)
		{
			NotifyActivating();
			yield return DebuffAction<Fragil>(Battle.Player, 0, Value1, 0, 0, startAutoDecreasing: false);
		}
	}
}
