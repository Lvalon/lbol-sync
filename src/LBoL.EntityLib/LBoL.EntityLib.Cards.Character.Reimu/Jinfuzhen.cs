using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Cards.Character.Reimu;

[UsedImplicitly]
public sealed class Jinfuzhen : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		EnemyUnit target = selector.SelectedEnemy;
		yield return AttackAction(target);
		if (Battle.Player.Shield > 0)
		{
			int? duration = Value1;
			yield return new ApplyStatusEffectAction<Vulnerable>(target, null, duration);
		}
	}
}
