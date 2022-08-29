using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Sakuya;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class SakuyaDio : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return BuffAction<KnifeWithLockedOn>(Value1);
		List<Card> list = Battle.HandZone.Where((Card card) => card is Knife).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in list)
		{
			item.DecreaseTurnCost(Mana);
		}
	}
}
