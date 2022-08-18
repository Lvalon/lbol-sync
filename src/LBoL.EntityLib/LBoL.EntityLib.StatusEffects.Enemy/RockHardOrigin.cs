using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public abstract class RockHardOrigin : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageTaking, OnDamageTaking);
	}

	private void OnDamageTaking(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack && damageInfo.Damage > 0f)
		{
			args.DamageInfo = damageInfo.ReduceActualDamageBy(Level);
			NotifyActivating();
			args.AddModifier(this);
		}
	}
}
