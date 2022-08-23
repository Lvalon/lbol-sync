using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Shiyou : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(GameRun.MoneyGained, OnMoneyChanged);
		ReactBattleEvent(GameRun.MoneyConsumed, OnMoneyChanged);
		ReactBattleEvent(GameRun.MoneyLost, OnMoneyChanged);
	}

	private IEnumerable<BattleAction> OnMoneyChanged(GameEventArgs args)
	{
		yield return new GainManaAction(Mana);
	}
}
