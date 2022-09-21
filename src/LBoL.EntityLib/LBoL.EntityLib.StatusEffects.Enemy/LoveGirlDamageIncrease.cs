using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class LoveGirlDamageIncrease : StatusEffect, IOpposing<LoveGirlDamageReduce>
{
	[UsedImplicitly]
	public int Rate => Level * 20;

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		damageInfo.Damage = damageInfo.Amount * (float)(100 + Rate) / 100f;
		args.DamageInfo = damageInfo;
		args.AddModifier(this);
	}

	public OpposeResult Oppose(LoveGirlDamageReduce other)
	{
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
