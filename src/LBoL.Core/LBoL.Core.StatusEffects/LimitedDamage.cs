using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class LimitedDamage : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Count = Limit;
		HandleOwnerEvent(unit.TurnStarting, OnTurnStarting);
		HandleOwnerEvent(unit.DamageTaking, OnDamageTaking);
		HandleOwnerEvent(unit.DamageReceived, OnDamageReceived);
	}

	private void OnTurnStarting(UnitEventArgs args)
	{
		Count = Limit;
	}

	private void OnDamageTaking(DamageEventArgs args)
	{
		int num = args.DamageInfo.Damage.RoundToInt() - Count - Owner.Shield - Owner.Block;
		if (num > 0)
		{
			args.DamageInfo = args.DamageInfo.ReduceActualDamageBy(num);
			NotifyActivating();
			args.AddModifier(this);
		}
	}

	private void OnDamageReceived(DamageEventArgs args)
	{
		Count -= args.DamageInfo.Damage.RoundToInt();
		if (Count < 0)
		{
			Count = 0;
		}
	}
}
