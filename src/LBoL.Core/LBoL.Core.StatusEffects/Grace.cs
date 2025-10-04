using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Grace : StatusEffect
{
	private bool _active;

	public override string UnitEffectName => "CallShenling";

	protected override void OnAdded(Unit unit)
	{
		_active = false;
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		HandleOwnerEvent(unit.BlockShieldGaining, OnBlockShieldGaining);
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
		ReactOwnerEvent(Battle.UsUsed, OnUsUsed);
		ReactOwnerEvent(Battle.SpecialResolved, OnSpecialResolved);
	}

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.IncreaseBy(Level);
			args.AddModifier(this);
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				_active = true;
			}
		}
	}

	private void OnBlockShieldGaining(BlockShieldEventArgs args)
	{
		if (args.Type == BlockShieldType.Direct)
		{
			return;
		}
		ActionCause cause = args.Cause;
		if (cause == ActionCause.Card || cause == ActionCause.OnlyCalculate || cause == ActionCause.Us)
		{
			if (args.HasBlock)
			{
				args.Block += Level;
			}
			if (args.HasShield)
			{
				args.Shield += Level;
			}
			args.AddModifier(this);
			if (args.Cause != ActionCause.OnlyCalculate)
			{
				_active = true;
			}
		}
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (_active)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}

	private IEnumerable<BattleAction> OnUsUsed(UsUsingEventArgs args)
	{
		if (_active)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}

	private IEnumerable<BattleAction> OnSpecialResolved(CardEventArgs args)
	{
		if (_active)
		{
			yield return new RemoveStatusEffectAction(this);
		}
	}
}
