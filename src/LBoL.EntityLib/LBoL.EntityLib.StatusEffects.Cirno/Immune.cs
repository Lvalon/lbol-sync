using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class Immune : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageTaking, OnDamageTaking);
	}

	private void OnDamageTaking(DamageEventArgs args)
	{
		int num = args.DamageInfo.Damage.RoundToInt();
		if (num > 0)
		{
			NotifyActivating();
			args.DamageInfo = args.DamageInfo.ReduceActualDamageBy(num);
			args.AddModifier(this);
		}
	}
}
