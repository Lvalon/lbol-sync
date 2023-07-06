using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class Dunwu : StatusEffect
{
	private bool _remove;

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.ManaLosing, OnManaLosing);
		HandleOwnerEvent(Battle.CardDiscarding, OnCardDiscarding);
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

	private void OnCardUsing(CardUsingEventArgs args)
	{
		if (args.Card.Cost.Corrected.Amount > 0)
		{
			_remove = true;
		}
	}

	private void OnCardUsed(CardUsingEventArgs args)
	{
		if (_remove)
		{
			React(new RemoveStatusEffectAction(this));
		}
		_remove = false;
	}

	private void OnCardDiscarding(CardEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd)
		{
			NotifyActivating();
			args.CancelBy(this);
		}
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
