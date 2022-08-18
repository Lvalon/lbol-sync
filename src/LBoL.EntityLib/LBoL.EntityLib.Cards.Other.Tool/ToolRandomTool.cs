using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Cards.Other.Tool;

[UsedImplicitly]
public sealed class ToolRandomTool : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyTool), Value1);
		Card[] array2 = array;
		foreach (Card obj in array2)
		{
			obj.IsCopy = true;
			obj.DeckCounter = 1;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(1, 1, array)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		yield return new AddCardsToHandAction(interaction.SelectedCards[0]);
	}
}
