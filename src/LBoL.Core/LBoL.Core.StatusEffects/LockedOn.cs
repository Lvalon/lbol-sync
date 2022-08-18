using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class LockedOn : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.TurnStarting, OnOwnerTurnStarting);
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
	}

	private void OnOwnerTurnStarting(UnitEventArgs args)
	{
		if (IsAutoDecreasing)
		{
			int level = Level - 1;
			Level = level;
			if (Level == 0)
			{
				React(new RemoveStatusEffectAction(this));
			}
		}
		else
		{
			IsAutoDecreasing = true;
		}
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		DamageInfo damageInfo = args.DamageInfo;
		if (damageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = damageInfo.IncreaseBy(Level);
			args.AddModifier(this);
		}
	}
}
