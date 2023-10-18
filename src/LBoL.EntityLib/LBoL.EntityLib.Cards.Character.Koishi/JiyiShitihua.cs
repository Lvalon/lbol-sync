using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class JiyiShitihua : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card != this && card.CardType == CardType.Attack).ToList();
		if (!list.Empty())
		{
			return new SelectCardInteraction(0, 1, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> selectedCards = ((SelectCardInteraction)precondition).SelectedCards;
			if (selectedCards.Count > 0)
			{
				Card card = selectedCards.FirstOrDefault().Clone();
				card.IsExile = true;
				card.FreeCost = true;
				yield return new AddCardsToHandAction(card);
			}
		}
		yield return AttackAction(selector);
	}
}
