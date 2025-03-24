using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ShoubiaoMazuiqiang : Exhibit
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
				if (GameRun.BattleRng.NextInt(0, 1) == 0)
				{
					yield return new ApplyStatusEffectAction<Weak>(item, 1, Value1);
				}
				else
				{
					yield return new ApplyStatusEffectAction<Vulnerable>(item, 1, Value1);
				}
			}
		}
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
