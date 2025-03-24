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
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class TimeMagic : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] cards = Battle.RollCardsWithoutManaLimit(new CardWeightTable(RarityWeightTable.NonCommon, OwnerWeightTable.AllOnes, CardTypeWeightTable.CanBeLoot), Value2, (CardConfig config) => config.Id != "TimeMagic");
		SelectCardInteraction interaction = new SelectCardInteraction(0, Value1, cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
		if (selectedCards.Count > 0)
		{
			foreach (Card item in selectedCards)
			{
				item.IsEthereal = true;
				item.IsExile = true;
				item.SetBaseCost(ManaGroup.Anys(item.ConfigCost.Amount));
				item.DecreaseTurnCost(Mana);
			}
			yield return new AddCardsToHandAction(selectedCards);
		}
		yield return BuffAction<TimeMagicSe>(Value1, 0, Value2);
		TimeMagicSe statusEffect = Battle.Player.GetStatusEffect<TimeMagicSe>();
		if (statusEffect != null)
		{
			statusEffect.Mana = Mana;
		}
	}
}
