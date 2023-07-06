using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class LilyChun : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = ((!IsUpgraded) ? Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Value1, (CardConfig config) => config.Cost.Amount == 1 && config.Id != Id).ToList() : Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Value1, (CardConfig config) => config.Cost.Amount == 1 && config.Id != Id).ToList());
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in list)
		{
			if (IsUpgraded)
			{
				item.SetTurnCost(Mana);
			}
			item.IsEthereal = true;
			item.IsExile = true;
		}
		yield return new AddCardsToHandAction(list);
	}
}
