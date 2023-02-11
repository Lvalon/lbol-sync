using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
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
		List<EnemyUnit> list = new List<EnemyUnit>();
		foreach (EnemyUnit item in Battle.EnemyGroup)
		{
			if (item.IsAlive && item.Config.RealName)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			yield return new DamageAction(Owner, list, DamageInfo.HpLose(Value1));
		}
	}
}
