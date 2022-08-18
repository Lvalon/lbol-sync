using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class ReimuUltR : UltimateSkill
{
	public ReimuUltR()
	{
		TargetType = TargetType.SingleEnemy;
		GunName = "ReimuSpell1";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		EnemyUnit enemy = selector.GetEnemy(Battle);
		yield return new DamageAction(Owner, enemy, Damage, GunName);
		yield return new DamageAction(Owner, enemy, Damage);
		yield return new DamageAction(Owner, enemy, Damage);
	}
}
