using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class InvincibleEternal : StatusEffect
{
	public override string UnitEffectName => "InvincibleLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageTaking, OnDamageTaking);
	}

	private void OnDamageTaking(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		int num = damageInfo.Damage.RoundToInt();
		if (num > 1)
		{
			NotifyActivating();
			args.DamageInfo = damageInfo.ReduceActualDamageBy(num - 1);
			args.AddModifier(this);
		}
	}
}
