using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class XiangziEcho : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = new List<Card>();
		foreach (Card item in Battle.HandZone)
		{
			if (item != this && item.CardType != CardType.Tool && !item.IsEcho && !item.IsCopy)
			{
				list.Add(item);
			}
		}
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, Value1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition == null)
		{
			yield break;
		}
		IReadOnlyList<Card> selectedCards = ((SelectHandInteraction)precondition).SelectedCards;
		if (!selectedCards.NotEmpty())
		{
			yield break;
		}
		foreach (Card item in selectedCards)
		{
			item.IsEcho = true;
		}
	}
}
