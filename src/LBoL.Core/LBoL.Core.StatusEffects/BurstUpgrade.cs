using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class BurstUpgrade : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		SetBurst();
		HandleOwnerEvent(Owner.StatusEffectAdding, OnOwnerStatusEffectAdding);
	}

	protected override void OnRemoved(Unit unit)
	{
		RecoveryBurst(unit);
	}

	public override bool Stack(StatusEffect other)
	{
		bool result = base.Stack(other);
		SetBurst();
		return result;
	}

	private void SetBurst()
	{
		Burst statusEffect = Owner.GetStatusEffect<Burst>();
		if (statusEffect != null)
		{
			NotifyActivating();
			statusEffect.DamageRate = 3;
		}
	}

	private void SetBurst(Burst burst)
	{
		if (burst != null)
		{
			NotifyActivating();
			burst.DamageRate = 3;
		}
	}

	private void RecoveryBurst(Unit unit)
	{
		Burst statusEffect = unit.GetStatusEffect<Burst>();
		if (statusEffect != null)
		{
			statusEffect.DamageRate = 2;
		}
	}

	private void OnOwnerStatusEffectAdding(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is Burst burst)
		{
			SetBurst(burst);
		}
	}
}
