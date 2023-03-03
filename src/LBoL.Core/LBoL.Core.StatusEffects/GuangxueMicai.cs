using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class GuangxueMicai : StatusEffect
{
	public override string UnitEffectName => "GuangxueMicaiLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack)
		{
			damageInfo.Damage = damageInfo.Amount * 0.5f;
			args.DamageInfo = damageInfo;
			args.AddModifier(this);
		}
	}
}
