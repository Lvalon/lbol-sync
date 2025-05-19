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
		foreach (var (unit2, source) in args.ArgsTable)
		{
			if (!unit2.IsAlive)
			{
				continue;
			}
			int num = source.Count((DamageEventArgs damageAgs) =>
			{
				DamageInfo damageInfo = damageAgs.DamageInfo;
				return damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f;
			});
			if (num > 0)
			{
				NotifyActivating();
				if (LouguanJianOwner is EnemyUnit enemyUnit && enemyUnit != Battle.LastAliveEnemy)
				{
					yield return new ApplyStatusEffectAction<EnemyLockedOn>(enemyUnit, Multiplier * num);
				}
				else
				{
					yield return new ApplyStatusEffectAction<LockedOn>(unit2, Multiplier * num);
				}
				OnTriggered();
			}
		}
	}
}
