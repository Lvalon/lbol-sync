using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.Colorless;

[UsedImplicitly]
public sealed class MoonSea : Card
{
	public override Interaction Precondition()
	{
		if (!IsUpgraded)
		{
			return null;
		}
		List<Card> cards = new List<Card>
		{
			Library.CreateCard<CManaCard>(),
			Library.CreateCard<UManaCard>()
		};
		return new SelectCardInteraction(1, 1, cards);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (precondition == null)
		{
			yield return new AddCardsToHandAction(Library.CreateCard<CManaCard>());
			yield break;
		}
		Card card = ((SelectCardInteraction)precondition)?.SelectedCards.FirstOrDefault();
		if (card != null)
		{
			yield return new AddCardsToHandAction(card);
		}
		else
		{
			yield return new AddCardsToHandAction(Library.CreateCard<CManaCard>());
		}
	}
}
