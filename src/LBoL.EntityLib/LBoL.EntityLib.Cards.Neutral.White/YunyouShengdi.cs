using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.White;

[UsedImplicitly]
public sealed class YunyouShengdi : Card
{
	private Card oneTargetHand;

	public override Interaction Precondition()
	{
		if (IsUpgraded)
		{
			return null;
		}
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this && hand.CanUpgradeAndPositive).ToList();
		if (list.Count == 1)
		{
			oneTargetHand = list[0];
		}
		if (list.Count <= 1)
		{
			return null;
		}
		return new SelectHandInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		if (IsUpgraded)
		{
			yield return UpgradeAllHandsAction();
		}
		else if (precondition != null)
		{
			Card card = ((SelectHandInteraction)precondition).SelectedCards[0];
			if (card != null)
			{
				yield return new UpgradeCardAction(card);
			}
		}
		else if (oneTargetHand != null)
		{
			yield return new UpgradeCardAction(oneTargetHand);
			oneTargetHand = null;
		}
	}
}
