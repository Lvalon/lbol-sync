using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiPlayDiscard : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.DiscardZone.ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(0, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null)
		{
			yield break;
		}
		IReadOnlyList<Card> selectedCards = ((SelectCardInteraction)precondition).SelectedCards;
		if (selectedCards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in selectedCards)
		{
			if (!item.IsFollowCard)
			{
				item.IsTempExile = true;
			}
			yield return new PlayCardAction(item);
		}
	}
}
