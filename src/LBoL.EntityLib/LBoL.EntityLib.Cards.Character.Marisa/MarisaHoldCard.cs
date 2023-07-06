using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Marisa;

[UsedImplicitly]
public sealed class MarisaHoldCard : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this && !hand.IsTempRetain && !hand.IsRetain && !hand.Summoned).ToList();
		if (!list.Empty())
		{
			return new SelectHandInteraction(0, Value1, list);
		}
		return null;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (precondition == null)
		{
			yield break;
		}
		foreach (Card selectedCard in ((SelectHandInteraction)precondition).SelectedCards)
		{
			if (!selectedCard.IsRetain && !selectedCard.Summoned)
			{
				selectedCard.IsTempRetain = true;
			}
		}
	}
}
