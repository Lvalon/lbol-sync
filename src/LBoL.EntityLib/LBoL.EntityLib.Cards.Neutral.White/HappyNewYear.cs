using System;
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
using LBoL.Core.StatusEffects;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class HappyNewYear : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card attack = Battle.RollCard(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), (CardConfig config) => config.Type == CardType.Attack);
		Card defense = Battle.RollCard(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), (CardConfig config) => config.Type == CardType.Defense);
		Card item = Battle.RollCard(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), (CardConfig config) =>
		{
			CardType type = config.Type;
			return (type == CardType.Attack || type == CardType.Defense) && config.Id != attack.Id && config.Id != defense.Id;
		});
		List<Card> cards = new List<Card> { attack, item, defense };
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card card = interaction.SelectedCard;
		yield return new AddCardsToHandAction(card);
		switch (card.CardType)
		{
		case CardType.Attack:
			yield return BuffAction<Firepower>(Value1);
			break;
		case CardType.Defense:
			yield return BuffAction<Spirit>(Value1);
			break;
		default:
			Debug.LogWarning($"{Name} should not roll card with type : {CardType}");
			throw new ArgumentOutOfRangeException();
		}
	}
}
