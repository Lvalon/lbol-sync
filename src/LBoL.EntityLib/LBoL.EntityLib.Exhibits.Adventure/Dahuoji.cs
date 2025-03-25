using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class Dahuoji : Exhibit
{
	public override string OverrideIconName
	{
		get
		{
			if (Counter != 0)
			{
				return Id + "Inactive";
			}
			return Id;
		}
	}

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
				int? duration = Value1;
				yield return new ApplyStatusEffectAction<Vulnerable>(unit2, null, duration);
				Counter = 1;
				Blackout = true;
				Active = false;
			}
		}
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}
}
