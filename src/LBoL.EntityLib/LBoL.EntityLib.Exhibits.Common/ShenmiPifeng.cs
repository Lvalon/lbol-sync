using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ShenmiPifeng : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnEnding, OnTurnEnding);
	}

	private IEnumerable<BattleAction> OnTurnEnding(UnitEventArgs args)
	{
		int num = Battle.HandZone.Count * Value1;
		if (num > 0)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Battle.Player, num, 0);
		}
	}
}
