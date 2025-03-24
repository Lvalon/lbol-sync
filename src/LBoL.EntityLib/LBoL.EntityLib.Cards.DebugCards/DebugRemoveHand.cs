using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.DebugCards;

[UsedImplicitly]
public sealed class DebugRemoveHand : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card != this).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, list.Count, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		SelectHandInteraction selectHandInteraction = (SelectHandInteraction)precondition;
		if (selectHandInteraction == null)
		{
			yield break;
		}
		IReadOnlyList<Card> selectedCards = selectHandInteraction.SelectedCards;
		foreach (Card item in selectedCards)
		{
			if (item.Battle != null)
			{
				yield return new RemoveCardAction(item);
			}
		}
	}
}
