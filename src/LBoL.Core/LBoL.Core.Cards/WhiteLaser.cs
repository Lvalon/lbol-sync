using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle;

namespace LBoL.Core.Cards;

[UsedImplicitly]
public sealed class WhiteLaser : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return AttackAction(selector);
		yield return DefenseAction(cast: false);
	}
}
