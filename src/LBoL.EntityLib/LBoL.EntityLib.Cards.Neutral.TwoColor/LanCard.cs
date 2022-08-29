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

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class LanCard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] cards = Battle.RollCards(new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), Value1, (CardConfig config) => config.Cost.Amount <= 5);
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		selectedCard.SetTurnCost(Mana);
		selectedCard.IsEthereal = true;
		selectedCard.IsExile = true;
		yield return new AddCardsToHandAction(selectedCard);
	}
}
