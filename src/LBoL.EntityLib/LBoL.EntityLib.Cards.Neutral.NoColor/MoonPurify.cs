using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.NoColor;

[UsedImplicitly]
public sealed class MoonPurify : Card
{
	public override Interaction Precondition()
	{
		if (!IsUpgraded)
		{
			return null;
		}
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this && !hand.IsPurified).ToList();
		if (list.Count <= 0)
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
			Card card = ((SelectHandInteraction)precondition)?.SelectedCards[0];
			if (card != null)
			{
				card.NotifyActivating();
				card.IsPurified = true;
			}
			yield break;
		}
		List<Card> list = Battle.HandZone.Where((Card card4) => !card4.IsPurified && card4.Cost.HasTrivial).ToList();
		if (list.Count > 0)
		{
			Card card2 = list.Sample(GameRun.BattleRng);
			card2.NotifyActivating();
			card2.IsPurified = true;
			yield break;
		}
		List<Card> list2 = Battle.HandZone.Where((Card card4) => !card4.IsPurified).ToList();
		if (list2.Count > 0)
		{
			Card card3 = list2.Sample(GameRun.BattleRng);
			card3.NotifyActivating();
			card3.IsPurified = true;
		}
	}
}
