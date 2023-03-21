using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class CirnoUltG : UltimateSkill
{
	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Blues(1) + ManaGroup.Greens(2) + ManaGroup.Philosophies(1);

	public CirnoUltG()
	{
		TargetType = TargetType.AllEnemies;
		GunName = "FrozenOrb";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		yield return new DamageAction(Owner, selector.GetEnemies(Battle), Damage, GunName);
		yield return new GainManaAction(Mana);
	}
}
