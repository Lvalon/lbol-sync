using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

[UsedImplicitly]
public sealed class NoAttackDamageNextTurn : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarting, OnOwnerTurnStarting);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarting(UnitEventArgs args)
	{
		yield return new ApplyStatusEffectAction<NoAttackDamageThisTurn>(Owner);
		yield return new RemoveStatusEffectAction(this);
	}
}
