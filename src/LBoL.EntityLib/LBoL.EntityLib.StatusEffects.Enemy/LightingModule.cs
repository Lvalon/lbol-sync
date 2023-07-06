using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class LightingModule : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatisticalTotalDamageDealt, OnStatisticalDamageDealt);
	}

	private IEnumerable<BattleAction> OnStatisticalDamageDealt(StatisticalDamageEventArgs args)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		foreach (var (unit2, source) in args.ArgsTable)
		{
			if (unit2.IsAlive)
			{
				int num = source.Count((DamageEventArgs damageAgs) =>
				{
					DamageInfo damageInfo = damageAgs.DamageInfo;
					return damageInfo.DamageType == DamageType.Attack && !damageInfo.IsGrazed;
				});
				if (num > 0)
				{
					NotifyActivating();
					yield return new AddCardsToDrawZoneAction(Library.CreateCards<Xingguang>(num * Level), DrawZoneTarget.Random);
				}
			}
		}
	}
}
