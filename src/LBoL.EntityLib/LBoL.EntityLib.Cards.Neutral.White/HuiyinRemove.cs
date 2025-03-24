using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class HuiyinRemove : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = GameRun.BaseDeckWithoutUnremovable.ToList();
		Card deckCardByInstanceId = GameRun.GetDeckCardByInstanceId(InstanceId);
		if (deckCardByInstanceId != null)
		{
			list.Remove(deckCardByInstanceId);
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card card = ((SelectCardInteraction)precondition)?.SelectedCards.FirstOrDefault();
		if (card != null)
		{
			GameRun.RemoveDeckCard(card);
		}
		yield break;
	}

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
