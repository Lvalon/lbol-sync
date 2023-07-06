using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class LifeGame : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		Card card = Battle.HandZone.TryGetValue(HandIndexWhenPlaying - 1);
		Card card2 = Battle.HandZone.TryGetValue(HandIndexWhenPlaying);
		if (card != null)
		{
			list.Add(card);
		}
		if (card2 != null)
		{
			list.Add(card2);
		}
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in list)
		{
			item.NotifyActivating();
			item.SetTurnCost(Mana);
		}
		if (IsUpgraded)
		{
			List<Card> list2 = list.Where((Card card3) => card3.CanUpgrade).ToList();
			if (list2.Count > 0)
			{
				yield return new UpgradeCardsAction(list2);
			}
		}
	}
}
