using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class LoveGirlDamageReduce : StatusEffect, IOpposing<LoveGirlDamageIncrease>
{
	[UsedImplicitly]
	public int Rate => Math.Min(100, Level * 20);

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
		React(PerformAction.EffectMessage(unit, "LoveGirlEffectManager", "Add", Level));
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		damageInfo.Damage = damageInfo.Amount * (float)(100 - Rate) / 100f;
		args.DamageInfo = damageInfo;
		args.AddModifier(this);
	}

	public OpposeResult Oppose(LoveGirlDamageIncrease other)
	{
		React(PerformAction.EffectMessage(Owner, "LoveGirlEffectManager", "Remove", other.Level));
		if (Level < other.Level)
		{
			other.Level -= Level;
			return OpposeResult.KeepOther;
		}
		if (Level == other.Level)
		{
			return OpposeResult.Neutralize;
		}
		Level -= other.Level;
		return OpposeResult.KeepSelf;
	}
}
