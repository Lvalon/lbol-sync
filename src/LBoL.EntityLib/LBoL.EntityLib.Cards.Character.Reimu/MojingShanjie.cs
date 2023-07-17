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
public sealed class MojingShanjie : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), Value1, (CardConfig config) => config.Type == CardType.Defense);
		if (array.Length != 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(array)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			selectedCard.SetTurnCost(Mana);
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
