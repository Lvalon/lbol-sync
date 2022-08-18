using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class RSakuyaWU1 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = Battle.HandZone.ToList();
		foreach (Card item in list)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Random);
		}
		yield return new ReshuffleAction();
		yield return new DrawManyCardAction(10 - Battle.HandZone.Count);
	}
}
