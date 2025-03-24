using System.Collections.Generic;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public class MoveCardAction : EventBattleAction<CardMovingEventArgs>
{
	public CardTransitionType TransitionType { get; private set; }

	public DreamCardsAction DreamCardsAction { get; internal set; }

	public MoveCardAction(Card card, CardZone dstZone)
	{
		BattleController.MoveCardCheck(card, dstZone);
		Args = new CardMovingEventArgs
		{
			Card = card,
			SourceZone = card.Zone,
			DestinationZone = dstZone
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		if (Args.DestinationZone == CardZone.Hand && Battle.HandZone.Count == Battle.MaxHand)
		{
			while (Battle.HandZone.Count == Battle.MaxHand && Battle.HandZone.Any((Card card) => card.IsAutoExile))
			{
				Card firstAutoExile = Battle.HandZone.FirstOrDefault((Card card) => card.IsAutoExile);
				if (firstAutoExile != null)
				{
					yield return CreatePhase("AutoExile", () =>
					{
						Battle.React(new ExileCardAction(firstAutoExile), Args.Card, ActionCause.AutoExile);
					});
				}
			}
		}
		yield return CreateEventPhase("Moving", Args, Battle.CardMoving);
		CardZone srcZone = Args.Card.Zone;
		IEnumerable<BattleAction> reactor = null;
		yield return CreatePhase("Main", () =>
		{
			if (!Args.IsCanceled)
			{
				CancelCause cancelCause = Battle.MoveCard(Args.Card, Args.DestinationZone);
				if (cancelCause != CancelCause.None)
				{
					Args.ForceCancelBecause(cancelCause);
				}
				else
				{
					reactor = Args.Card.OnMove(srcZone, Args.DestinationZone);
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
		yield return CreateEventPhase("Moved", Args, Battle.CardMoved);
	}
}
