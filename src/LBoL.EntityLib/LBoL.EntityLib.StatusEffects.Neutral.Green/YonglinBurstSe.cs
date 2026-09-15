using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.Green;

[UsedImplicitly]
public sealed class YonglinBurstSe : StatusEffect
{
	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	public override string UnitEffectName => "YonglingBurst";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.MultiplyBy(DamageRate);
			args.AddModifier(this);
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				NotifyActivating();
			}
		}
	}
}
