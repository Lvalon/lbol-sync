using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class Vampire : StatusEffect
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
		bool activated = false;
		int totalheal = 0;
		foreach (var (source, source2) in args.ArgsTable)
		{
			foreach (DamageEventArgs item in from amount in source2
				where amount.DamageInfo.DamageType == DamageType.Attack
				where amount.DamageInfo.Damage > 0f
				select amount)
			{
				totalheal += item.DamageInfo.Damage.ToInt();
			}
			if (totalheal > 0 && !activated)
			{
				NotifyActivating();
				activated = true;
				yield return new HealAction(source, Owner, totalheal, HealType.Vampire, 0f);
			}
		}
	}

	private IEnumerable<BattleAction> OnOwnerDamageDealt(DamageEventArgs args)
	{
		int heal = args.DamageInfo.Damage.RoundToInt();
		if (heal > 0)
		{
			NotifyActivating();
			yield return PerformAction.Gun(args.Target, args.Source, "RemiliaDrain", 1f);
			yield return new HealAction(Owner, Owner, heal, HealType.Base, 0f);
		}
	}
}
