using System;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Weak : StatusEffect
{
	[UsedImplicitly]
	public int Value
	{
		get
		{
			GameRunController gameRun = GameRun;
			if (gameRun == null || !(Owner is EnemyUnit))
			{
				return 30;
			}
			return Math.Min(30 + gameRun.WeakExtraPercentage, 100);
		}
	}

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack)
		{
			damageInfo.Damage = damageInfo.Amount * (1f - (float)Value / 100f);
			args.DamageInfo = damageInfo;
			args.AddModifier(this);
		}
	}
}
