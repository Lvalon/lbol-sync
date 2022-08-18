using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class USakuyaWW2 : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (!list.Empty())
		{
			return new SelectCardInteraction(0, Value1, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (precondition == null)
		{
			yield break;
		}
		IReadOnlyList<Card> cards = ((SelectCardInteraction)precondition).SelectedCards;
		if (cards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in cards)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Top);
		}
		foreach (Card item2 in cards)
		{
			if (item2.Cost.TrivialColorCount == 0)
			{
				yield return new DrawCardAction();
			}
		}
	}
}
