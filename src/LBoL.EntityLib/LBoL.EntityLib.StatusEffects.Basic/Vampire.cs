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

namespace LBoL.EntityLib.StatusEffects.Basic;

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
		int totalHeal = 0;
		foreach (var (source, source2) in args.ArgsTable)
		{
			foreach (DamageEventArgs item in from amount in source2
				where amount.DamageInfo.DamageType == DamageType.Attack
				where amount.DamageInfo.Damage > 0f
				select amount)
			{
				totalHeal += item.DamageInfo.Damage.ToInt();
			}
			if (totalHeal > 0 && !activated)
			{
				NotifyActivating();
				activated = true;
				yield return new HealAction(source, Owner, totalHeal, HealType.Vampire, 0f);
			}
		}
	}
}
