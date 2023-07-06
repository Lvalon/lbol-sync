using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FairyAllOut : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		List<Card> list = Battle.HandZone.Where((Card card) => card.CardType == CardType.Friend && card.Summoned).ToList();
		foreach (Card item in list)
		{
			IEnumerable<BattleAction> passiveActions = item.GetPassiveActions();
			if (passiveActions == null)
			{
				continue;
			}
			foreach (BattleAction item2 in passiveActions)
			{
				yield return item2;
			}
		}
	}
}
