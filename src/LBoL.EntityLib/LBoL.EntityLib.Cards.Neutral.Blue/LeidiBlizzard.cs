using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Neutral.Blue;

namespace LBoL.EntityLib.Cards.Neutral.Blue;

[UsedImplicitly]
public sealed class LeidiBlizzard : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		foreach (BattleAction item in DebuffAction<ChillSe>(selector.GetUnits(Battle), Value1))
		{
			yield return item;
		}
	}
}
