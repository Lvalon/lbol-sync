using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DiscardAction : EventBattleAction<CardEventArgs>
{
	public CardTransitionType TransitionType { get; private set; }

	public CardZone SourceZone { get; private set; }

	public DiscardAction(Card card)
	{
		Args = new CardEventArgs
		{
			Card = card
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("Discarding", Args, Battle.CardDiscarding);
		SourceZone = Args.Card.Zone;
		IEnumerable<BattleAction> reactor = null;
		yield return CreatePhase("Main", () =>
		{
			if (!Args.IsCanceled)
			{
				CancelCause cancelCause = Battle.Discard(Args.Card);
				if (cancelCause != CancelCause.None)
				{
					Args.ForceCancelBecause(cancelCause);
				}
				else
				{
					reactor = Args.Card.OnDiscard(SourceZone);
					if (reactor != null && Args.Card.OnDiscardVisual)
					{
						TransitionType = CardTransitionType.SpecialBegin;
					}
				}
			}
		}, hasViewer: true);
		if (reactor != null)
		{
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialDiscard", () =>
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
			if (Args.Card.OnDiscardVisual)
			{
				TransitionType = CardTransitionType.SpecialEnd;
				yield return CreatePhase("SpecialDiscarded", () =>
				{
				}, hasViewer: true);
			}
		}
		yield return CreateEventPhase("Discarded", Args, Battle.CardDiscarded);
	}
}
