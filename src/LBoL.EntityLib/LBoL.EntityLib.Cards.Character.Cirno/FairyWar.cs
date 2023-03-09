using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class FairyWar : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		IEnumerable<Card> enumerable = Battle.ExileZone.Where((Card c) => c.IsAutoExile);
		foreach (Card item in enumerable)
		{
			yield return new MoveCardAction(item, CardZone.Hand);
		}
	}
}
