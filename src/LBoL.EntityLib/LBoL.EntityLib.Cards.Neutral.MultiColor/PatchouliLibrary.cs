using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Cards.Neutral.MultiColor;

[UsedImplicitly]
public sealed class PatchouliLibrary : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new GainManaAction(Mana);
		List<Card> list = Battle.RollCards(new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), Value1).ToList();
		if (Value2 > 0)
		{
			list.AddRange(Battle.RollCards(new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), Value2));
		}
		if (list.Count > 0)
		{
			SelectCardInteraction interaction = new SelectCardInteraction(1, 1, list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card card = interaction.SelectedCards.FirstOrDefault();
			if (card != null)
			{
				card.IsEthereal = true;
				card.IsExile = true;
				yield return new AddCardsToHandAction(card);
			}
		}
	}
}
