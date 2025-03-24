using System.Collections.Generic;
using System.Linq;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.Core.Battle.BattleActions;

public sealed class DreamCardsToHandAction : SimpleAction
{
	internal override IEnumerable<Phase> GetPhases()
	{
		List<Card> list = Battle.DrawZone.Where((Card card) => card.IsDreamCard).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(0, 1, list)
		{
			Description = "SelectCard.DreamCardsToHand".Localize()
		};
		yield return CreatePhase("Select", () =>
		{
			React(new InteractionAction(interaction));
		});
		IReadOnlyList<Card> selected = interaction.SelectedCards;
		if (selected.Count > 0)
		{
			yield return CreatePhase("MoveToHand", () =>
			{
				foreach (Card item in selected)
				{
					React(new MoveCardAction(item, CardZone.Hand));
				}
			});
		}
		foreach (Card item2 in Battle.EnumerateAllCards())
		{
			item2.IsDreamCard = false;
		}
	}
}
