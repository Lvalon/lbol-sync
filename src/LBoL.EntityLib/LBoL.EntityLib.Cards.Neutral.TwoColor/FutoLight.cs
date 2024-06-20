using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class FutoLight : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		foreach (Card item in Battle.HandZone)
		{
			if (item.Cost.Amount > 1)
			{
				item.NotifyActivating();
				item.SetTurnCost(Mana);
			}
		}
		yield break;
	}
}
