using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.UltimateSkills;

[UsedImplicitly]
public sealed class SakuyaUltU : UltimateSkill
{
	public SakuyaUltU()
	{
		TargetType = TargetType.Self;
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector)
	{
		yield return PerformAction.Spell(Owner, "The World");
		yield return PerformAction.Effect(Battle.Player, "ExtraTime");
		yield return PerformAction.Sfx("ExtraTurnLaunch");
		yield return PerformAction.Animation(Battle.Player, "spell", 1.6f);
		yield return new ApplyStatusEffectAction<ExtraTurn>(Battle.Player, 1);
		yield return new RequestEndPlayerTurnAction();
	}
}
