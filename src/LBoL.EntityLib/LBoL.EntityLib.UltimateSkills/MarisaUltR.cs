using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class MarisaUltR : UltimateSkill
{
	public MarisaUltR()
	{
		TargetType = TargetType.AllEnemies;
		GunName = "MasterSpark";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		yield return new DamageAction(Owner, selector.GetUnits(Battle), Damage, GunName);
	}
}
