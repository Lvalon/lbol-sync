using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Cirno;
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
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		Unit key;
		IReadOnlyList<DamageEventArgs> value;
		bool activated;
		if (args.ActionSource is StarFriend)
		{
			activated = false;
			foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item in args.ArgsTable)
			{
				item.Deconstruct(out key, out value);
				Unit unit = key;
				IReadOnlyList<DamageEventArgs> source = value;
				if (!unit.IsAlive)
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
					yield return new ApplyStatusEffectAction<LockedOn>(unit, Level * num);
				}
			}
		}
		if (!(args.ActionSource is FairyAllOut))
		{
			yield break;
		}
		activated = false;
		foreach (KeyValuePair<Unit, IReadOnlyList<DamageEventArgs>> item2 in args.ArgsTable)
		{
			item2.Deconstruct(out key, out value);
			Unit unit2 = key;
			IReadOnlyList<DamageEventArgs> source2 = value;
			if (!unit2.IsAlive)
			{
				continue;
			}
			int num2 = source2.Count((DamageEventArgs damageAgs) =>
			{
				if (damageAgs.GunName == StarFriend.PassiveGunName)
				{
					DamageInfo damageInfo = damageAgs.DamageInfo;
					if (damageInfo.DamageType == DamageType.Attack)
					{
						return damageInfo.Amount > 0f;
					}
					return false;
				}
				return false;
			});
			if (num2 > 0)
			{
				if (!activated)
				{
					NotifyActivating();
					activated = true;
				}
				yield return new ApplyStatusEffectAction<LockedOn>(unit2, Level * num2);
			}
		}
	}
}
