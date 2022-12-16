using System.Collections.Generic;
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
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Value1, (CardConfig config) => config.Cost.Amount == 1 && config.Id != Id);
		Card[] array2 = array;
		foreach (Card card in array2)
		{
			if (IsUpgraded)
			{
				card.SetTurnCost(Mana);
			}
			card.IsEthereal = true;
			card.IsExile = true;
		}
		yield return new AddCardsToHandAction(array);
	}
}
