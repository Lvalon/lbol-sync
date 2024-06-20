using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class MoodPassion : Mood
{
	[UsedImplicitly]
	public int Percentage
	{
		get
		{
			if (Owner == null || !Owner.HasStatusEffect<LunaticPassionSe>())
			{
				return 50;
			}
			return 100;
		}
	}

	private float Ratio => ((float)Percentage + 100f) / 100f;

	public override string UnitEffectName => "BenwoLoop";

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		HandleOwnerEvent(Owner.DamageDealing, OnDamageDealing);
		HandleOwnerEvent(Owner.DamageReceiving, OnDamageReceiving);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(Ratio);
			args.AddModifier(this);
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				NotifyActivating();
			}
		}
	}

	private void OnDamageReceiving(DamageEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(Ratio);
			args.AddModifier(this);
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				NotifyActivating();
			}
		}
	}
}
