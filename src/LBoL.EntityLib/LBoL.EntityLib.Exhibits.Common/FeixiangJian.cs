using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class FeixiangJian : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		if (!Battle.BattleShouldEnd)
		{
			yield return new DamageAction(Owner, Battle.EnemyGroup.Alives, DamageInfo.Reaction(Value1), "ExhFeixiang");
			Blackout = true;
		}
	}
}
