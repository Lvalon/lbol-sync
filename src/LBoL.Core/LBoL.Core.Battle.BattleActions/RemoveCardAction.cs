using LBoL.Core.Cards;
using LBoL.Core.Exhibits;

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
		if (Battle.Player.IsInTurn && Battle.GameRun.YichuiPiaoFlag > 0 && Battle.HandZone.Count == 0)
		{
			YichuiPiao exhibit = Battle.Player.GetExhibit<YichuiPiao>();
			exhibit.NotifyActivating();
			Battle.React(new DrawCardsToSpecificAction(), exhibit, ActionCause.Exhibit);
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.CardRemoved);
	}
}
