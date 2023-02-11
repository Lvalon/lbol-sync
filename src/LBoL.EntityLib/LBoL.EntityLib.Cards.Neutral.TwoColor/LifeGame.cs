using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class LifeGame : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = Battle.HandZone.Concat(Battle.DiscardZone).ToList();
		foreach (Card item in list)
		{
			yield return new MoveCardToDrawZoneAction(item, DrawZoneTarget.Random);
		}
		yield return new ReshuffleAction();
		yield return new DrawManyCardAction(Value1);
	}
}
