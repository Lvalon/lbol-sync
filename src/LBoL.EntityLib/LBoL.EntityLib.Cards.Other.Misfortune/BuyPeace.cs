using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

[UsedImplicitly]
public sealed class BuyPeace : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand && Battle.GameRun.Money > 0)
		{
			NotifyActivating();
			yield return new LoseMoneyAction(Value1);
			yield return new HealAction(Battle.Player, Battle.Player, Value2);
		}
	}
}
