using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class MoonPurify : Card
{
	private Card oneTargetHand;

	public override Interaction Precondition()
	{
		if (IsUpgraded)
		{
			return null;
		}
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this && hand.Cost.HasTrivial).ToList();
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
		if (precondition != null)
		{
			((SelectHandInteraction)precondition).SelectedCards[0]?.SetKeyword(Keyword.Purified, value: true);
		}
		else if (oneTargetHand != null)
		{
			oneTargetHand.SetKeyword(Keyword.Purified, value: true);
			oneTargetHand = null;
		}
		yield return null;
	}
}
