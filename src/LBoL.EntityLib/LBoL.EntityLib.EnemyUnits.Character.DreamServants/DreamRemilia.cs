using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character.DreamServants;

[UsedImplicitly]
public sealed class DreamRemilia : EnemyUnit
{
	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<DreamServant>(this));
		int? limit = Count2;
		React(new ApplyStatusEffectAction<ScarletDestiny>(this, null, null, null, limit));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return AttackMove(GetSpellCardName(null, 2), Gun1, Damage1, 2, isAccuracy: false, multiGun: false, withSpell: true);
	}
}
