using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class AbsorbSpirit : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnding, OnTurnEnding);
	}

	private IEnumerable<BattleAction> OnTurnEnding(UnitEventArgs args)
	{
		NotifyActivating();
		yield return new ApplyStatusEffectAction<Spirit>(Owner, Level);
	}
}
