using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Attributes;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class BurstUpgrade : StatusEffect
{
	[LocalizeProperty(IsDecorated = true)]
	[UsedImplicitly]
	private string ExtraDescription { get; set; }

	protected override string GetBaseDescription()
	{
		if (Limit != 1)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription;
	}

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
			statusEffect.Mana = ManaGroup.Philosophies((Limit == 1) ? 3 : 2);
		}
	}

	private void SetBurst(Burst burst)
	{
		if (burst != null)
		{
			NotifyActivating();
			burst.DamageRate = 3;
			burst.Mana = ManaGroup.Philosophies((Limit == 1) ? 3 : 2);
		}
	}

	private void RecoveryBurst(Unit unit)
	{
		Burst statusEffect = unit.GetStatusEffect<Burst>();
		if (statusEffect != null)
		{
			statusEffect.DamageRate = 2;
			statusEffect.Mana = ManaGroup.Philosophies(2);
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
