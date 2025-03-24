using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class TiangouXiangji : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		foreach (EnemyUnit item in Battle.EnemyGroup)
		{
			if (item.IsAlive)
			{
				yield return new ApplyStatusEffectAction<LockedOn>(item, Value1);
			}
		}
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
