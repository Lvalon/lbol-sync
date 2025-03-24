using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

[UsedImplicitly]
public sealed class Inspiration : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		string effectName = "Inspiration" + Level;
		React(PerformAction.Effect(Owner, effectName));
	}

	public override bool Stack(StatusEffect other)
	{
		string effectName = "Inspiration" + (Level + 1);
		React(PerformAction.Effect(Owner, effectName));
		return base.Stack(other);
	}

	public override IEnumerable<BattleAction> StackAction(Unit targetOwner, int targetLevel)
	{
		yield return new ApplyStatusEffectAction<MoodEpiphany>(targetOwner, targetLevel);
	}
}
