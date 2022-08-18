using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Attributes;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class ReadBook : Card
{
	[UsedImplicitly]
	[LocalizeProperty(IsDecorated = true)]
	private string ExtraDescription1 { get; set; }

	protected override string GetBaseDescription()
	{
		if (!DebutActive)
		{
			return ExtraDescription1;
		}
		return base.GetBaseDescription();
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (Battle.BattleShouldEnd || !DebutActive)
		{
			yield break;
		}
		Card[] array = Battle.RollCards(new CardWeightTable(RarityWeightTable.BattleCard, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), Value1, (CardConfig config) => config.Colors.Count > 0 && config.Colors.All((ManaColor color) => color == ManaColor.White || color == ManaColor.Blue));
		if (array.Length != 0)
		{
			MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(array)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card selectedCard = interaction.SelectedCard;
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
