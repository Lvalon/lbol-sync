using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class XinliZhenliao : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		XinliBenwo item = Library.CreateCard<XinliBenwo>();
		XinliChaowo item2 = Library.CreateCard<XinliChaowo>();
		XinliDunwu item3 = Library.CreateCard<XinliDunwu>();
		List<Card> cards = new List<Card> { item, item2, item3 };
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		if (selectedCard != null)
		{
			yield return new AddCardsToHandAction(selectedCard);
		}
	}
}
