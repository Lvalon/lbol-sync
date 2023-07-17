using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FairyTeam : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card card) => card != this && card.CardType == CardType.Friend).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(0, list.Count, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IReadOnlyList<Card> cards = ((SelectHandInteraction)precondition)?.SelectedCards;
		int gunTimes = 1;
		if (cards != null && cards.Count > 0)
		{
			gunTimes += cards.Count;
			yield return new ExileManyCardAction(cards);
			ManaGroup value = cards.Aggregate(ManaGroup.Empty, (ManaGroup manaGroup, Card card) => manaGroup + card.ConfigCostAnyToColorless(baseCost: true));
			yield return new GainManaAction(value);
		}
		CardGuns = new Guns(GunName, gunTimes);
		foreach (GunPair gunPair in CardGuns.GunPairs)
		{
			yield return AttackAction(selector, gunPair);
		}
	}
}
