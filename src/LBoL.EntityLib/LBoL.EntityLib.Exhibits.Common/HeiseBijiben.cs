using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class HeiseBijiben : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		List<EnemyUnit> realNameEnemies = new List<EnemyUnit>();
		foreach (EnemyUnit item in Battle.EnemyGroup)
		{
			if (item.IsAlive && item.Config.RealName)
			{
				realNameEnemies.Add(item);
			}
		}
		if (realNameEnemies.Count > 0)
		{
			yield return new DamageAction(Owner, realNameEnemies, DamageInfo.HpLose(Value1));
			List<EnemyUnit> list = realNameEnemies.Where((EnemyUnit enemy) => enemy.IsAlive).ToList();
			foreach (EnemyUnit item2 in list)
			{
				int? duration = Value2;
				yield return new ApplyStatusEffectAction<Vulnerable>(item2, null, duration);
			}
		}
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
