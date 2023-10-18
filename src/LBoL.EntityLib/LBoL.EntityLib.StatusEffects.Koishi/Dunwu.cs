using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Dunwu : StatusEffect
{
	private bool _cardUsed;

	private bool _manaPayed;

	public override string UnitEffectName => "DunwuLoop";

	protected override void OnAdded(Unit unit)
	{
		_cardUsed = false;
		_manaPayed = false;
		HandleOwnerEvent(Battle.ManaLosing, OnManaLosing);
		HandleOwnerEvent(Battle.CardMoving, OnCardMoving);
		HandleOwnerEvent(Battle.CardUsing, OnCardUsing);
		HandleOwnerEvent(Battle.CardUsed, OnCardUsed);
		Chaowo statusEffect = unit.GetStatusEffect<Chaowo>();
		if (statusEffect != null)
		{
			React(new RemoveStatusEffectAction(statusEffect));
		}
		Benwo statusEffect2 = unit.GetStatusEffect<Benwo>();
		if (statusEffect2 != null)
		{
			React(new RemoveStatusEffectAction(statusEffect2));
		}
	}

	private void OnCardMoving(CardMovingEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd)
		{
			NotifyActivating();
			args.CancelBy(this);
		}
	}

	public override bool Stack(StatusEffect other)
	{
		bool result = base.Stack(other);
		_cardUsed = false;
		_manaPayed = false;
		return result;
	}

	private void OnCardUsing(CardUsingEventArgs args)
	{
		_cardUsed = true;
		if (args.Card.Cost.Corrected.Amount > 0)
		{
			_manaPayed = true;
		}
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (_manaPayed && _cardUsed)
		{
			React(new RemoveStatusEffectAction(this));
		}
		_manaPayed = false;
		_cardUsed = false;
	}

	private void OnManaLosing(ManaEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd && !args.Value.IsEmpty)
		{
			NotifyActivating();
			args.CancelBy(this);
		}
	}
}
