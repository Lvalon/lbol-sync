using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Enemy;

public sealed class BlackResidue : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand)
		{
			NotifyActivating();
			yield return LoseLifeAction(Value1);
		}
	}
}
