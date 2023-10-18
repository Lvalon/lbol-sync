using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Benwo : StatusEffect
{
	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	public override string UnitEffectName => "BenwoLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
		Chaowo statusEffect = unit.GetStatusEffect<Chaowo>();
		if (statusEffect != null)
		{
			React(new RemoveStatusEffectAction(statusEffect));
		}
		Dunwu statusEffect2 = unit.GetStatusEffect<Dunwu>();
		if (statusEffect2 != null)
		{
			React(new RemoveStatusEffectAction(statusEffect2));
		}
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

	private void OnDamageReceiving(DamageEventArgs args)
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
