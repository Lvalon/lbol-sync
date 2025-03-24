using System.Collections.Generic;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class PlayTwiceAction : EventBattleAction<CardUsingEventArgs>
{
	private Card _twiceTokenCard;

	public PlayTwiceAction(Card card, CardUsingEventArgs args)
	{
		_twiceTokenCard = card;
		Args = args.Clone();
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Move Clone", () =>
		{
			if (Battle.AddCardToFollowArea(_twiceTokenCard) != CancelCause.None)
			{
				Args.IsModified = true;
			}
			Args.CanCancel = false;
		}, hasViewer: true);
		Card twiceTokenCard = _twiceTokenCard;
		if (twiceTokenCard != null && twiceTokenCard.Zone == CardZone.FollowArea)
		{
			yield return CreatePhase("Play Clone", () =>
			{
				React(new PlayCardAction(_twiceTokenCard, Args.Selector, Args.ConsumingMana));
			});
		}
	}
}
