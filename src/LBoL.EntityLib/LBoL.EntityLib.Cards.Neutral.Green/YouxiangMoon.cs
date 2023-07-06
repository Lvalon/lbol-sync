using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Character.Cirno;

namespace LBoL.EntityLib.Cards.Neutral.Green;

[UsedImplicitly]
public sealed class YouxiangMoon : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Value1 > 0)
		{
			yield return new AddCardsToHandAction(Library.CreateCards<SummerFlower>(Value1));
		}
		yield return BuffAction<YouxiangMoonSe>(1);
	}
}
