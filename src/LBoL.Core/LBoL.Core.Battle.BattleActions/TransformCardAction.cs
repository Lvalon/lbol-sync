using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class TransformCardAction : EventBattleAction<CardTransformEventArgs>
{
	public TransformCardAction(Card sourceCard, Card destinationCard)
	{
		Args = new CardTransformEventArgs
		{
			SourceCard = sourceCard,
			DestinationCard = destinationCard
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreateEventPhase("Transforming", Args, Battle.CardTransforming);
		yield return CreatePhase("Main", () =>
		{
			if (!Args.IsCanceled)
			{
				CancelCause cancelCause = Battle.TransformCard(Args.SourceCard, Args.DestinationCard);
				if (cancelCause != CancelCause.None)
				{
					Args.ForceCancelBecause(cancelCause);
				}
			}
		}, hasViewer: true);
		yield return CreateEventPhase("Transformed", Args, Battle.CardTransformed);
	}
}
