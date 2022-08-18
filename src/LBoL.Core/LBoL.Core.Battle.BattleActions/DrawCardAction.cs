using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DrawCardAction : EventBattleAction<CardEventArgs>
{
	public CardTransitionType TransitionType { get; private set; }

	public DrawCardAction()
	{
		Args = new CardEventArgs();
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("Predraw", Args, Battle.Predraw);
		if (Battle.HandZone.Count == 10)
		{
			yield return CreatePhase("HandFull", () =>
			{
				Battle.NotifyMessage(BattleMessage.HandFull);
				Args.ForceCancelBecause(CancelCause.HandFull);
			});
		}
		if (Battle.DrawZone.Empty() && !Battle.DiscardZone.Empty())
		{
			yield return CreatePhase("Reshuffle", () =>
			{
				Battle.React(new ReshuffleAction(), null, ActionCause.None);
			});
			if (Battle.HandZone.Count == 10)
			{
				yield return CreatePhase("HandFull", () =>
				{
					Battle.NotifyMessage(BattleMessage.HandFull);
					Args.ForceCancelBecause(CancelCause.HandFull);
				});
			}
		}
		if (Battle.DrawZone.Empty())
		{
			yield return CreatePhase("EmptyDraw", () =>
			{
				Battle.NotifyMessage(BattleMessage.EmptyDraw);
				Args.ForceCancelBecause(CancelCause.EmptyDraw);
			});
		}
		Args.Card = Battle.DrawZone[0];
		Args.IsModified = true;
		Args.CanCancel = false;
		yield return CreateEventPhase("CardDrawing", Args, Battle.CardDrawing);
		IEnumerable<BattleAction> reactor = null;
		yield return CreatePhase("Main", () =>
		{
			Card card = Battle.DrawCard();
			if (card != Args.Card)
			{
				Debug.LogError("Drawing card is modified, drawing " + Args.Card.DebugName + ", drawn " + (card?.DebugName ?? "<null>"));
				Args.Card = card;
			}
			if (Args.Card == null)
			{
				Args.ForceCancelBecause(CancelCause.Failure);
			}
			else
			{
				reactor = Args.Card.OnDraw();
				if (reactor != null && Args.Card.OnDrawVisual)
				{
					TransitionType = CardTransitionType.SpecialBegin;
				}
			}
		}, hasViewer: true);
		if (reactor != null)
		{
			List<DamageAction> damageActions = new List<DamageAction>();
			yield return CreatePhase("SpecialDraw", () =>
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
			if (Args.Card.OnDrawVisual)
			{
				TransitionType = CardTransitionType.SpecialEnd;
				yield return CreatePhase("SpecialDrawn", () =>
				{
				}, hasViewer: true);
			}
		}
		if (!Args.IsCanceled && Args.Card.IsReplenish)
		{
			yield return CreatePhase("Replenish", () =>
			{
				Battle.React(new DrawCardAction(), Args.Card, ActionCause.Card);
			});
		}
		yield return CreateEventPhase("CardDrawn", Args, Battle.CardDrawn);
	}
}
