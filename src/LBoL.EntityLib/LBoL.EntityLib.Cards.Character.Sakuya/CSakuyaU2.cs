using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class CSakuyaU2 : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return DefenseAction();
		yield return new ScryAction(Scry);
		List<Card> source = Battle.DrawZone.Take(Value1).ToList();
		foreach (Card item in source.Where((Card c) => c.Cost.TrivialColorCount == 0 && c.Zone != CardZone.Hand && Battle.HandZone.Count < 10))
		{
			yield return new DrawSelectedCardAction(item);
		}
	}
}
