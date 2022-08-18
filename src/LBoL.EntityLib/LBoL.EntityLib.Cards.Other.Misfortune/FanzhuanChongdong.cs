using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Other.Misfortune;

[UsedImplicitly]
public sealed class FanzhuanChongdong : Card
{
	private bool LifeGained { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		HandleBattleEvent(Battle.Player.TurnStarting, OnTurnStarting);
		HandleBattleEvent(Battle.Player.HealingReceived, OnHealingReceived);
		ReactBattleEvent(Battle.Player.TurnEnding, OnPlayerTurnEnding);
	}

	private void OnTurnStarting(UnitEventArgs args)
	{
		LifeGained = false;
	}

	private void OnHealingReceived(HealEventArgs args)
	{
		LifeGained = true;
	}

	private IEnumerable<BattleAction> OnPlayerTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Zone == CardZone.Hand && !LifeGained)
		{
			NotifyActivating();
			yield return LoseLifeAction(Value1);
		}
	}
}
