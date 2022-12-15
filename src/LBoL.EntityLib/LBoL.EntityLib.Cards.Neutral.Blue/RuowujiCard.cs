using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class RuowujiCard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			int num = SynergyAmount(consumingMana, ManaColor.Blue, 2);
			int gg = SynergyAmount(consumingMana, ManaColor.Green, 2);
			if (num > 0)
			{
				yield return new GainManaAction(ManaGroup.Greens(num));
			}
			if (gg > 0)
			{
				yield return new GainManaAction(ManaGroup.Blues(gg));
			}
		}
	}
}
