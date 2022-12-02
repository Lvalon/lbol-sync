using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Neutral.NoColor;

namespace LBoL.EntityLib.Cards.Neutral.TwoColor;

[UsedImplicitly]
public sealed class MeilingRain : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		int num = SynergyAmount(consumingMana, ManaColor.Any);
		yield return new CastBlockShieldAction(Battle.Player, Battle.Player, num * Value1, 0);
		yield return new DrawManyCardAction(Value1);
		int count = SynergyAmount(consumingMana, ManaColor.Philosophy, 2);
		yield return new AddCardsToHandAction(Library.CreateCards<GManaCard>(count));
	}
}
