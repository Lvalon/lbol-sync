using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class MoveCardToDrawZoneAction : EventBattleAction<CardMovingToDrawZoneEventArgs>
{
	public CardTransitionType TransitionType { get; private set; }

	public MoveCardToDrawZoneAction([NotNull] Card card, DrawZoneTarget target)
	{
		Args = new CardMovingToDrawZoneEventArgs
		{
			Card = card,
			SourceZone = card.Zone,
			DrawZoneTarget = target
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("Moving", Args, Battle.CardMovingToDrawZone);
		CardZone srcZone = Args.Card.Zone;
		IEnumerable<BattleAction> reactor = null;
		yield return CreatePhase("Main", () =>
		{
			if (!Args.IsCanceled)
			{
				CancelCause cancelCause = Battle.MoveCardToDrawZone(Args.Card, Args.DrawZoneTarget);
				if (cancelCause != CancelCause.None)
				{
					Args.ForceCancelBecause(cancelCause);
				}
				else
				{
					reactor = Args.Card.OnMove(srcZone, CardZone.Draw);
					if (reactor != null && Args.Card.OnMoveVisual)
					{
						TransitionType = CardTransitionType.SpecialBegin;
					}
				}
			}
		}, hasViewer: true);
		if (reactor != null)
		{
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialMove", () =>
			{
				React(new Reactor(StatisticalTotalDamageAction.WrapReactorWithStats(reactor, damageActions)), Args.Card, ActionCause.Card);
			});
			if (damageActions.NotEmpty())
			{
				yield return CreatePhase("Statistics", () =>
				{
					Battle.React(new StatisticalTotalDamageAction(damageActions), Args.Card, ActionCause.Card);
				});
			}
			if (Args.Card.OnMoveVisual)
			{
				TransitionType = CardTransitionType.SpecialEnd;
				yield return CreatePhase("SpecialMoved", () =>
				{
				}, hasViewer: true);
			}
		}
		yield return CreateEventPhase("Moved", Args, Battle.CardMovedToDrawZone);
	}
}
