using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class MaoyuBlock : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatisticalTotalDamageReceived, OnOwnerStatisticalTotalDamageReceived);
	}

	private IEnumerable<BattleAction> OnOwnerStatisticalTotalDamageReceived(StatisticalDamageEventArgs totalArgs)
	{
		if (!Owner.IsAlive)
		{
			yield break;
		}
		foreach (var (_, readOnlyList2) in totalArgs.ArgsTable)
		{
			foreach (DamageEventArgs item in readOnlyList2)
			{
				DamageInfo damageInfo = item.DamageInfo;
				if (damageInfo.DamageType == DamageType.Attack && damageInfo.Amount > 0f)
				{
					NotifyActivating();
					yield return new CastBlockShieldAction(Owner, new BlockInfo(Level, BlockShieldType.Direct), cast: false);
					yield return new RemoveStatusEffectAction(this);
					yield break;
				}
			}
		}
	}
}
