using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class CSakuyaWU1 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> preHands = Battle.HandZone.ToList();
		yield return new DrawManyCardAction(preHands.Count);
		foreach (Card item in preHands)
		{
			if (item != null)
			{
				yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Top);
			}
		}
		yield return new DamageAction(Battle.Player, selector.GetUnits(Battle), DamageInfo.Attack(Battle.DrawZone.Count), GunName);
	}
}
