using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DrawSelectedCardAction : EventBattleAction<CardEventArgs>
{
	public CardTransitionType TransitionType { get; private set; }

	public DrawSelectedCardAction(Card card)
	{
		Args = new CardEventArgs
		{
			Card = card
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		if (Battle.HandZone.Count == Battle.MaxHand)
		{
			Card firstAutoExile = Battle.HandZone.FirstOrDefault((Card card) => card.IsAutoExile);
			if (firstAutoExile != null)
			{
				yield return CreatePhase("AutoExile", () =>
				{
					Battle.React(new ExileCardAction(firstAutoExile), Args.Card, ActionCause.AutoExile);
				});
			}
			else
			{
				yield return CreatePhase("HandFull", () =>
				{
					Battle.NotifyMessage(BattleMessage.HandFull);
					Args.ForceCancelBecause(CancelCause.HandFull);
				});
			}
		}
		yield return CreateEventPhase("CardDrawing", Args, Battle.CardDrawing);
		IEnumerable<BattleAction> reactor = null;
		yield return CreatePhase("Main", () =>
		{
			Args.Card = Battle.DrawSelectedCard(Args.Card);
			if (Args.Card == null)
			{
				Args.ForceCancelBecause(CancelCause.Failure);
			}
			else
			{
				Args.CanCancel = false;
				reactor = Args.Card.OnDraw();
				if (reactor != null && Args.Card.OnDrawVisual)
				{
					TransitionType = CardTransitionType.SpecialBegin;
				}
			}
			Args.IsModified = true;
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
		if (!Args.IsCanceled && Args.Card.IsPlentiful && Args.Card.PlentifulMana.HasValue && !Args.Card.PlentifulHappenThisTurn)
		{
			yield return CreatePhase("Plentiful", () =>
			{
				Battle.React(new GainManaAction(Args.Card.PlentifulMana.Value), Args.Card, ActionCause.Card);
				Args.Card.PlentifulHappenThisTurn = true;
			});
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
