using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Collaboration;

[UsedImplicitly]
public sealed class MarisaShopTwnm : DisposableCard
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = GameRun.CurrentStage.GetShopNormalCards().ToList();
		list.AddRange(GameRun.CurrentStage.GetShopToolCards(2));
		if (list.Count > 0)
		{
			SelectCardInteraction interaction = new SelectCardInteraction(0, 1, list)
			{
				Source = this
			};
			yield return new InteractionAction(interaction);
			Card card = interaction.SelectedCards.FirstOrDefault();
			if (card != null)
			{
				GameRun.AddDeckCard(card);
				Card item = card.CloneAndGiveTheSameInstanceId();
				yield return new AddCardsToHandAction(new List<Card> { item }, AddCardsType.Normal, dontSetInstanceId: true);
			}
		}
	}
}
