using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Mixins;

internal interface ILouguanJian : INotifyActivating
{
	BattleController Battle { get; }

	Unit LouguanJianOwner { get; }

	int Multiplier { get; }

	void OnTriggered()
	{
	}

	IEnumerable<BattleAction> OnStatisticalDamageDealt(StatisticalDamageEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (var (target, source) in args.ArgsTable)
		{
			if (!target.IsAlive)
			{
				continue;
			}
			int count = source.Count((DamageEventArgs damageAgs) =>
			{
				DamageInfo damageInfo = damageAgs.DamageInfo;
				return damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f;
			});
			if (count > 0)
			{
				NotifyActivating();
				if (LouguanJianOwner is EnemyUnit enemyUnit && enemyUnit != Battle.LastAliveEnemy)
				{
					yield return new ApplyStatusEffectAction<EnemyLockedOn>(enemyUnit, Multiplier * count);
				}
				yield return new ApplyStatusEffectAction<LockedOn>(target, Multiplier * count);
				OnTriggered();
			}
		}
	}
}
