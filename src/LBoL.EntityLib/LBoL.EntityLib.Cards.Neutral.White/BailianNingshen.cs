using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class BailianNingshen : Card
{
	private string ExtraDescription1 => LocalizeProperty("ExtraDescription1", decorated: true);

	protected override string GetBaseDescription()
	{
		if (DebutActive || !IsUpgraded)
		{
			return base.GetBaseDescription();
		}
		return ExtraDescription1;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), Value1);
		if (array.Length != 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(array)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			selectedCard.SetTurnCost(Mana);
			selectedCard.IsEthereal = true;
			selectedCard.IsExile = true;
			yield return new AddCardsToHandAction(selectedCard);
			if (PlayInTriggered)
			{
				yield return new AddCardsToHandAction(Library.CreateCard<WManaCard>());
			}
		}
	}
}
