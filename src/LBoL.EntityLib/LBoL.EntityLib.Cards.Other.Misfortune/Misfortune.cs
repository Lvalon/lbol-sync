using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

[UsedImplicitly]
public sealed class Misfortune : Card
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnTurnEnding);
	}

	private IEnumerable<BattleAction> OnTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			int num = GameRun.Money / 100 * Value1;
			if (Zone == CardZone.Hand && num > 0)
			{
				NotifyActivating();
				yield return LoseLifeAction(num);
			}
		}
	}
}
