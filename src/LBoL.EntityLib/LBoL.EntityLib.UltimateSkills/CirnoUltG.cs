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
	public ManaGroup GainMana => ManaGroup.Philosophies((GameRun == null) ? 1 : (GameRun.UltimateUseCount + 1));

	[UsedImplicitly]
	public ManaGroup Mana => ManaGroup.Philosophies(1);

	public CirnoUltG()
	{
		TargetType = TargetType.AllEnemies;
		GunName = "冰晶绽放";
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		yield return new DamageAction(Owner, selector.GetEnemies(Battle), Damage, GunName);
		if (!Battle.BattleShouldEnd)
		{
			yield return new GainManaAction(GainMana);
		}
	}
}
