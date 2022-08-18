using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class EnemyEnergy : StatusEffect, IOpposing<EnemyEnergyNegative>
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs args)
	{
		int num = args.DamageInfo.Damage.RoundToInt();
		if (num > 0)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<EnemyEnergy>(Owner, num);
		}
	}

	public OpposeResult Oppose(EnemyEnergyNegative other)
	{
		Level = Math.Max(0, Level - other.Level);
		return OpposeResult.KeepSelf;
	}
}
