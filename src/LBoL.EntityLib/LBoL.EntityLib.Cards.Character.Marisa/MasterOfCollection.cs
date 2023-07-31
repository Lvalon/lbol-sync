using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Marisa;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class MasterOfCollection : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this && !hand.IsRetain).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, Value2, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (precondition != null)
		{
			IReadOnlyList<Card> selectedCards = ((SelectHandInteraction)precondition).SelectedCards;
			if (selectedCards.NotEmpty())
			{
				foreach (Card item in selectedCards)
				{
					item.IsRetain = true;
				}
			}
		}
		yield return BuffAction<MasterOfCollectionSe>(Value1);
	}
}
