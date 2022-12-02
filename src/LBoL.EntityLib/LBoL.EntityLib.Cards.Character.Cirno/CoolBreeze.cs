using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.EntityLib.StatusEffects.Cirno;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CoolBreeze : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (selector.SelectedEnemy.HasStatusEffect<Cold>())
		{
			DeltaDamage += Value1;
		}
		yield return AttackAction(selector);
	}
}
