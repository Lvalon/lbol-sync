using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Cards.Other.Enemy;

public abstract class AyaNewsSp : Card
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
			yield return DebuffAction<SpiritNegative>(Battle.Player, Value1);
		}
	}
}
