using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Cirno;
using LBoL.EntityLib.StatusEffects.Neutral.Blue;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class CirnoUltU : UltimateSkill
{
	public CirnoUltU()
	{
		TargetType = TargetType.SingleEnemy;
		GunName = "FrozenOrb";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		EnemyUnit enemy = selector.GetEnemy(Battle);
		yield return new DamageAction(Owner, Battle.AllAliveEnemies, Damage, GunName);
		if (!Battle.BattleShouldEnd && (enemy == null || enemy.IsAlive))
		{
			yield return new ApplyStatusEffectAction<Cold>(enemy);
			yield return new ApplyStatusEffectAction<ChillSe>(enemy, Value1);
		}
	}
}
