using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Sakuya;

[UsedImplicitly]
public sealed class EvilMaidDoubleAttack : StatusEffect
{
	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack && args.ActionSource is Card)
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
