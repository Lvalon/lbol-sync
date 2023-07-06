using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.JadeBoxes;

[UsedImplicitly]
public sealed class CatchGoblin : JadeBox
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		EnemyUnit randomAliveEnemy = Battle.RandomAliveEnemy;
		int? duration = Value1;
		yield return new ApplyStatusEffectAction<CatchGoblinSe>(randomAliveEnemy, null, duration);
	}
}
