using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class ColdChain : Card
{
	public override Interaction Precondition()
	{
		IReadOnlyList<Card> drawZoneIndexOrder = Battle.DrawZoneIndexOrder;
		if (drawZoneIndexOrder.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(0, Value1, drawZoneIndexOrder);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IReadOnlyList<Card> readOnlyList = ((SelectCardInteraction)precondition)?.SelectedCards;
		if (readOnlyList == null || readOnlyList.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in readOnlyList)
		{
			item.IsRetain = true;
			yield return new MoveCardAction(item, CardZone.Hand);
		}
	}
}
