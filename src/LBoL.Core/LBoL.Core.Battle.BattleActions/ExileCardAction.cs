using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using LBoL.Core.Exhibits;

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
		SourceZone = Args.Card.Zone;
		if (SourceZone == CardZone.Exile)
		{
			Args.ForceCancelBecause(CancelCause.AlreadyExiled);
		}
		yield return CreateEventPhase("Exiling", Args, Battle.CardExiling);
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
		if (Battle.Player.IsInTurn && Battle.GameRun.YichuiPiaoFlag > 0 && Battle.HandZone.Count == 0)
		{
			yield return CreatePhase("AfterExile", () =>
			{
				YichuiPiao exhibit = Battle.Player.GetExhibit<YichuiPiao>();
				exhibit.NotifyActivating();
				Battle.React(new DrawCardsToSpecificAction(), exhibit, ActionCause.Exhibit);
			});
		}
	}
}
