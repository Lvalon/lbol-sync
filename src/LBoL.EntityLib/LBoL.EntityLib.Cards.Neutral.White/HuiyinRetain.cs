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
public sealed class HuiyinRetain : Card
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
		yield return DefenseAction();
		if (precondition == null)
		{
			yield break;
		}
		IReadOnlyList<Card> cards = ((SelectCardInteraction)precondition).SelectedCards;
		foreach (Card item in cards)
		{
			yield return new MoveCardAction(item, CardZone.Hand);
		}
		foreach (Card item2 in cards)
		{
			if (item2.Zone == CardZone.Hand && !item2.IsRetain)
			{
				item2.IsTempRetain = true;
			}
		}
	}
}
