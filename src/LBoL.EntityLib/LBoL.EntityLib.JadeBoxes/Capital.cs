using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using UnityEngine;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class Capital : JadeBox
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnTurnEnding);
		ReactBattleEvent(Battle.BattleEnding, OnBattleEnding);
	}

	private IEnumerable<BattleAction> OnTurnEnding(UnitEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			int num = GameRun.Money / Value1 * Value2;
			if (num > 0)
			{
				yield return new DamageAction(Battle.Player, Battle.Player, DamageInfo.HpLose(num));
			}
		}
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs args)
	{
		int money = Mathf.CeilToInt((float)(GameRun.Money * Value3) / 100f);
		yield return new GainMoneyAction(money);
	}
}
