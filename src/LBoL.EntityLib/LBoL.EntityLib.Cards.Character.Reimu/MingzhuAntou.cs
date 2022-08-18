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

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class MingzhuAntou : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] cards = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), Value1, (CardConfig config) => config.Type == CardType.Defense);
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		selectedCard.SetTurnCost(Mana);
		yield return new AddCardsToHandAction(selectedCard);
	}
}
