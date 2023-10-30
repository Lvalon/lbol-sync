using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class MindEnlight : StatusEffect
{
	public override string UnitEffectName => "DunwuLoop";

	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.ManaLosing, OnManaLosing);
		HandleOwnerEvent(Battle.CardMoving, OnCardMoving);
		HandleOwnerEvent(Battle.AllEnemyTurnStarted, (GameEventArgs _) =>
		{
			React(new RemoveStatusEffectAction(this));
		});
		if (unit.TryGetStatusEffect<MindPeace>(out var statusEffect))
		{
			React(new RemoveStatusEffectAction(statusEffect));
		}
		if (unit.TryGetStatusEffect<MindPassion>(out var statusEffect2))
		{
			React(new RemoveStatusEffectAction(statusEffect2));
		}
	}

	private void OnCardMoving(CardMovingEventArgs args)
	{
		if (args.Cause == ActionCause.TurnEnd)
		{
			NotifyActivating();
			if (args.Card.CardType != CardType.Misfortune || args.Card.CardType != CardType.Status)
			{
				args.CancelBy(this);
			}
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
