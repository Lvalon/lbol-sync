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

namespace LBoL.EntityLib.Cards.DebugCards;

[UsedImplicitly]
public sealed class DebugAddRandomCardsSlow : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] cards = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Value1 * 2, (CardConfig config) => config.Id != Id);
		List<Card> cards2 = cards.Take(Value1).ToList();
		yield return new AddCardsToDrawZoneAction(cards2, DrawZoneTarget.Random, AddCardsType.OneByOne);
		List<Card> cards3 = cards.TakeLast(Value1).ToList();
		yield return new AddCardsToDiscardAction(cards3, AddCardsType.OneByOne);
	}
}
