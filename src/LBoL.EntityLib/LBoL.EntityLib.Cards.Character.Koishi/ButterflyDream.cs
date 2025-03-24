using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.StatusEffects.Koishi;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class ButterflyDream : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] array = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Value1, (CardConfig config) => config.Rarity == Rarity.Rare && config.Id != "ButterflyDream" && !config.IsXCost);
		Card[] array2 = array;
		foreach (Card obj in array2)
		{
			obj.IsReplenish = true;
			obj.IsEthereal = true;
			obj.IsExile = true;
			obj.SetBaseCost(ManaGroup.Anys(obj.ConfigCost.Amount));
		}
		yield return new AddCardsToDrawZoneAction(array, DrawZoneTarget.Top);
		yield return BuffAction<ButterflyDreamSe>(Value1);
	}
}
