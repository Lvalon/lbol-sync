using System.Linq;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class ReshuffleAction : SimpleEventBattleAction<GameEventArgs>
{
	public ReshuffleAction()
	{
		Args = new GameEventArgs
		{
			CanCancel = false
		};
	}

	protected override void PreEventPhase()
	{
		Trigger(Battle.Reshuffling);
	}

	protected override void MainPhase()
	{
		Battle.Reshuffle();
		if (Battle.DrawZone.Any((Card card) => card.IsDreamCard))
		{
			React(new Reactor(new DreamCardsToHandAction()));
			return;
		}
		foreach (Card item in Battle.EnumerateAllCards())
		{
			item.IsDreamCard = false;
		}
	}

	protected override void PostEventPhase()
	{
		Trigger(Battle.Reshuffled);
	}
}
