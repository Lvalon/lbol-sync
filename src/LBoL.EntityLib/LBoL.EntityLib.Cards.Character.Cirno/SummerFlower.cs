using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class SummerFlower : Card
{
	protected override int AdditionalDamage
	{
		get
		{
			if (Battle == null)
			{
				return 0;
			}
			return GetSeLevel<SummerFlowerSe>();
		}
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		if (!Battle.BattleShouldEnd)
		{
			yield return BuffAction<SummerFlowerSe>(Value1);
		}
	}
}
