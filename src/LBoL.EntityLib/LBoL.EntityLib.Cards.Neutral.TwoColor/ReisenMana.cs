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
		List<Card> list = new List<Card>();
		int num = 0;
		if (IsUpgraded)
		{
			list.AddRange(Library.CreateCards<UManaCard>(2));
			list.AddRange(Library.CreateCards<RManaCard>(2));
			num = 2;
		}
		else
		{
			list.Add(Library.CreateCard<UManaCard>());
			list.Add(Library.CreateCard<RManaCard>());
			num = 1;
		}
		return new SelectCardInteraction(num, num, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			SelectCardInteraction selectCardInteraction = (SelectCardInteraction)precondition;
			if (IsUpgraded)
			{
				yield return new AddCardsToHandAction(selectCardInteraction.SelectedCards);
				yield break;
			}
			List<Card> cards = new List<Card>
			{
				selectCardInteraction.SelectedCards[0],
				selectCardInteraction.SelectedCards[0].Clone()
			};
			yield return new AddCardsToHandAction(cards);
		}
	}
}
