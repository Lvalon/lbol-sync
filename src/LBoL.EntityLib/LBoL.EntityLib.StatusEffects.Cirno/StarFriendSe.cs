using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Cirno.Friend;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class StarFriendSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.StatisticalTotalDamageDealt, OnStatisticalDamageDealt);
	}

	private IEnumerable<BattleAction> OnStatisticalDamageDealt(StatisticalDamageEventArgs args)
	{
		if (Battle.BattleShouldEnd || !(args.ActionSource is StarFriend))
		{
			yield break;
		}
		bool activated = false;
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
				if (!activated)
				{
					NotifyActivating();
					activated = true;
				}
				yield return new ApplyStatusEffectAction<LockedOn>(unit2, Level * num);
			}
		}
	}
}
