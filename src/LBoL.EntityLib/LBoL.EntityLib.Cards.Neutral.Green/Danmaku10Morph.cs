using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class Danmaku10Morph : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = new List<Card>();
		list.Add(Library.CreateCard<MorphFrog>());
		list.Add(Library.CreateCard<MorphBird>());
		list.Add(Library.CreateCard<MorphMan>());
		list.Add(Library.CreateCard<MorphDog>());
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		yield return new AddCardsToHandAction(selectedCard);
	}
}
