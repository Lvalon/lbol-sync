using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Duandai : Exhibit
{
	protected override void OnEnterBattle()
	{
		EnemyType enemyType = Battle.EnemyGroup.EnemyType;
		if (enemyType == EnemyType.Elite || enemyType == EnemyType.Boss)
		{
			ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
		}
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs args)
	{
		NotifyActivating();
		yield return new GainManaAction(Mana);
	}
}
