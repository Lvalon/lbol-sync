using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

public sealed class FreezeBulletSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.StatisticalTotalDamageReceived, OnStatisticalDamageReceived);
		ReactOwnerEvent(Owner.TurnStarted, OnOwnerTurnStarted);
	}

	private IEnumerable<BattleAction> OnStatisticalDamageReceived(StatisticalDamageEventArgs args)
	{
		if (args.DamageSource == Owner || !args.DamageSource.IsAlive)
		{
			yield break;
		}
		foreach (var (unit2, source) in args.ArgsTable)
		{
			if (unit2 == Owner && source.Any((DamageEventArgs damage) => damage.DamageInfo.DamageType == DamageType.Attack))
			{
				NotifyActivating();
				yield return PerformAction.Gun(Owner, args.DamageSource, "冻结弹幕");
				yield return new ApplyStatusEffectAction<Cold>(args.DamageSource);
				int level = Level - 1;
				Level = level;
				if (Level == 0)
				{
					yield return new RemoveStatusEffectAction(this);
				}
			}
		}
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarted(UnitEventArgs args)
	{
		yield return new RemoveStatusEffectAction(this);
	}
}
