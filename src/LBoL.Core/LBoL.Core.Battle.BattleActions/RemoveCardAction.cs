using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class RemoveCardAction : SimpleEventBattleAction<CardEventArgs>
{
	public RemoveCardAction(Card card)
	{
		Args = new CardEventArgs
		{
			Card = card
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.CardRemoving);
	}

	protected override void MainPhase()
	{
		Battle.RemoveCard(Args.Card);
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.CardRemoved);
	}
}
