using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class ShopSearch : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.DrawZoneToShow.Where((Card card) =>
		{
			CardType cardType = card.CardType;
			return cardType == CardType.Attack || cardType == CardType.Defense;
		}).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(Value1, Value1, list);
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
			yield return new MoveCardAction(item, CardZone.Hand);
		}
	}
}
