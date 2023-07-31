using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class ChooseFriend : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] array = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.AllOnes, CardTypeWeightTable.OnlyFriend), Value1, (CardConfig config) => config.Cost.Amount < 5);
		Card[] array2 = array;
		foreach (Card obj in array2)
		{
			obj.SetBaseCost(ManaGroup.Anys(obj.ConfigCost.Amount));
		}
		SelectCardInteraction interaction = new SelectCardInteraction(0, Value2, array)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
		if (selectedCards.Count > 0)
		{
			yield return new AddCardsToHandAction(selectedCards);
		}
	}
}
