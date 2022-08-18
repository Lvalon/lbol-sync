using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class RetainAction : EventBattleAction<CardEventArgs>
{
	public CardTransitionType TransitionType { get; private set; }

	public RetainAction(Card card)
	{
		Args = new CardEventArgs
		{
			Card = card,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("Retaining", Args, Battle.CardRetaining);
		IEnumerable<BattleAction> reactor = null;
		yield return CreatePhase("Main", () =>
		{
			reactor = Args.Card.OnRetain();
		}, hasViewer: true);
		if (reactor != null)
		{
			bool specialReacting = Args.Card.OnRetainVisual;
			if (specialReacting)
			{
				TransitionType = CardTransitionType.SpecialBegin;
			}
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialRetain", () =>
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
			if (specialReacting)
			{
				TransitionType = CardTransitionType.SpecialEnd;
				yield return CreatePhase("SpecialRetained", () =>
				{
				}, hasViewer: true);
			}
		}
		yield return CreateEventPhase("Retained", Args, Battle.CardRetained);
	}
}
