using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

public sealed class USakuyaW1 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new CastBlockShieldAction(Battle.Player, Block);
		List<Card> list = Battle.HandZone.Where((Card hand) => hand is Knife).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in list)
		{
			yield return new ExileCardAction(item);
			yield return new DrawManyCardAction(Value1);
			yield return new CastBlockShieldAction(Battle.Player, Shield, BlockShieldType.Normal, cast: false);
		}
	}
}
