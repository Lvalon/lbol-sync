using System;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class LimitedDamage : StatusEffect
{
	private int _internalCount;

	protected override void OnAdded(Unit unit)
	{
		_internalCount = Limit;
		Count = _internalCount;
		HandleOwnerEvent(unit.TurnStarting, OnTurnStarting);
		HandleOwnerEvent(unit.DamageTaking, OnDamageTaking);
		HandleOwnerEvent(unit.DamageReceived, OnDamageReceived);
	}

	private void OnTurnStarting(UnitEventArgs args)
	{
		_internalCount = Limit;
		Count = _internalCount;
		Highlight = false;
	}

	private void OnDamageTaking(DamageEventArgs args)
	{
		int num = args.DamageInfo.Damage.RoundToInt() - _internalCount;
		if (num > 0)
		{
			args.DamageInfo = args.DamageInfo.ReduceActualDamageBy(num);
			NotifyActivating();
			args.AddModifier(this);
		}
		_internalCount -= args.DamageInfo.Damage.RoundToInt();
	}

	private void OnDamageReceived(DamageEventArgs args)
	{
		Count = Math.Max(_internalCount, 0);
		if (Count == 0)
		{
			Highlight = true;
		}
	}
}
