using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class Sleep : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		if (unit is EnemyUnit && Owner.Shield < Level)
		{
			React(new CastBlockShieldAction(Owner, Owner, new ShieldInfo(Level - Owner.Shield, BlockShieldType.Direct), cast: false));
		}
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(UnitEventArgs args)
	{
		if (Owner.Shield < Level)
		{
			yield return new CastBlockShieldAction(Owner, Owner, new ShieldInfo(Level - Owner.Shield, BlockShieldType.Direct), cast: false);
		}
	}
}
