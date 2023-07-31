using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class DroneBlock : StatusEffect
{
	public override string UnitEffectName => "DroneBlockLoop";

	protected override void OnAdded(Unit unit)
	{
		if (unit is EnemyUnit)
		{
			React(new CastBlockShieldAction(Owner, Owner, new BlockInfo(Level, BlockShieldType.Direct), cast: false));
		}
		ReactOwnerEvent(Owner.TurnEnding, OnOwnerTurnEnding);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnding(UnitEventArgs args)
	{
		yield return new CastBlockShieldAction(Owner, Owner, new BlockInfo(Level, BlockShieldType.Direct), cast: false);
	}
}
