using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class ReisenMana : Card
{
	public override Interaction Precondition()
	{
		List<Card> cards = new List<Card>
		{
			Library.CreateCard<UManaCard>(),
			Library.CreateCard<RManaCard>()
		};
		return new SelectCardInteraction(1, 1, cards);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			SelectCardInteraction selectCardInteraction = (SelectCardInteraction)precondition;
			List<Card> cards = new List<Card>
			{
				selectCardInteraction.SelectedCards[0],
				selectCardInteraction.SelectedCards[0].Clone()
			};
			yield return new AddCardsToHandAction(cards);
		}
	}
}
