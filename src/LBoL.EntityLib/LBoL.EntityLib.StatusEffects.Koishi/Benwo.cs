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
	private bool _cardUsed;

	[UsedImplicitly]
	public int DamageRate { get; set; } = 2;

	protected override void OnAdded(Unit unit)
	{
		_cardUsed = false;
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
		HandleOwnerEvent(unit.DamageReceiving, OnDamageReceiving);
		HandleOwnerEvent(Battle.CardUsing, OnCardUsing);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		HandleOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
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

	private void OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Battle.Player.HasStatusEffect<BenwoAbilitySe>())
		{
			React(new RemoveStatusEffectAction(this));
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool result = base.Stack(other);
		_cardUsed = false;
		return result;
	}

	private void OnCardUsing(CardUsingEventArgs args)
	{
		_cardUsed = true;
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (_cardUsed)
		{
			if (args.Card.CardType != CardType.Attack)
			{
				React(new ExileCardAction(args.Card));
				React(new CastBlockShieldAction(Owner, Owner, 5, 0, BlockShieldType.Direct, cast: false));
			}
			if (!Battle.Player.HasStatusEffect<BenwoAbilitySe>())
			{
				React(new RemoveStatusEffectAction(this));
			}
		}
		_cardUsed = false;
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
