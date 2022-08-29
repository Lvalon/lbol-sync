using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class ExileCardAction : EventBattleAction<CardEventArgs>
{
	public CardTransitionType TransitionType { get; private set; }

	public CardZone SourceZone { get; private set; }

	public ExileManyCardAction ManyCardAction { get; private set; }

	public ExileCardAction(Card card)
	{
		Args = new CardEventArgs
		{
			Card = card
		};
	}

	public ExileCardAction(Card card, ExileManyCardAction action)
	{
		Args = new CardEventArgs
		{
			Card = card
		};
		ManyCardAction = action;
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("Exiling", Args, Battle.CardExiling);
		SourceZone = Args.Card.Zone;
		IEnumerable<BattleAction> reactor = null;
		yield return CreatePhase("Main", () =>
		{
			if (!Args.IsCanceled)
			{
				CancelCause cancelCause = Battle.ExileCard(Args.Card);
				if (cancelCause != CancelCause.None)
				{
					Args.ForceCancelBecause(cancelCause);
				}
				else
				{
					reactor = Args.Card.OnExile(SourceZone);
					if (reactor != null && Args.Card.OnExileVisual)
					{
						TransitionType = CardTransitionType.SpecialBegin;
					}
				}
			}
		}, hasViewer: true);
		if (reactor != null)
		{
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialExile", () =>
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
			if (Args.Card.OnExileVisual)
			{
				TransitionType = CardTransitionType.SpecialEnd;
				yield return CreatePhase("SpecialExiled", () =>
				{
				}, hasViewer: true);
			}
		}
		yield return CreateEventPhase("Exiled", Args, Battle.CardExiled);
	}
}
