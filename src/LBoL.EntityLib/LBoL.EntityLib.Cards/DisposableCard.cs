using System.Collections.Generic;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards;

public abstract class DisposableCard : Card
{
	public override IEnumerable<BattleAction> AfterUseAction()
	{
		Card deckCardByInstanceId = GameRun.GetDeckCardByInstanceId(InstanceId);
		if (deckCardByInstanceId != null)
		{
			GameRun.RemoveDeckCard(deckCardByInstanceId, triggerVisual: false);
		}
		yield return new RemoveCardAction(this);
	}

	public override IEnumerable<BattleAction> AfterFollowPlayAction()
	{
		Card deckCardByInstanceId = GameRun.GetDeckCardByInstanceId(InstanceId);
		if (deckCardByInstanceId != null)
		{
			GameRun.RemoveDeckCard(deckCardByInstanceId, triggerVisual: false);
		}
		yield return new RemoveCardAction(this);
	}
}
