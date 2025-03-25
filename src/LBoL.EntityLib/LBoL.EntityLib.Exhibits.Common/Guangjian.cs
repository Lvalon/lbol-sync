using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Guangjian : Exhibit
{
	protected override void OnEnterBattle()
	{
		Counter = 0;
		ReactBattleEvent(Battle.Player.StatisticalTotalDamageDealt, OnStatisticalDamageDealt);
		Active = true;
	}

	private IEnumerable<BattleAction> OnStatisticalDamageDealt(StatisticalDamageEventArgs args)
	{
		if (Battle.BattleShouldEnd || Counter == 1)
		{
			yield break;
		}
		bool activated = false;
		foreach (var (unit2, source) in args.ArgsTable)
		{
			if (unit2.IsAlive && source.Count((DamageEventArgs damageAgs) =>
			{
				DamageInfo damageInfo = damageAgs.DamageInfo;
				return damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f;
			}) > 0)
			{
				if (!activated)
				{
					NotifyActivating();
					activated = true;
				}
				yield return new ApplyStatusEffectAction<LockedOn>(unit2, Value1);
				Counter = 1;
				Active = false;
				Blackout = true;
			}
		}
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}
}
