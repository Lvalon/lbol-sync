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
public sealed class HuanxiangTouying : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		List<Card> list = new List<Card>();
		for (int i = 1; i <= Value1; i++)
		{
			int amount = i;
			list.Add(Battle.RollCard(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), (CardConfig config) => config.Cost.Amount == amount));
		}
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		selectedCard.IsEthereal = true;
		selectedCard.IsExile = true;
		yield return new AddCardsToHandAction(selectedCard);
	}
}
