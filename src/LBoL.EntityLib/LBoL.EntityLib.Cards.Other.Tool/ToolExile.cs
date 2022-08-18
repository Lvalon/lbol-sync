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

namespace LBoL.EntityLib.Cards.Other.Tool;

[UsedImplicitly]
public sealed class ToolExile : Card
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
		if (selectHandInteraction != null)
		{
			IReadOnlyList<Card> selectedCards = selectHandInteraction.SelectedCards;
			if (selectedCards.Count > 0)
			{
				yield return new ExileManyCardAction(selectedCards);
			}
		}
	}
}
