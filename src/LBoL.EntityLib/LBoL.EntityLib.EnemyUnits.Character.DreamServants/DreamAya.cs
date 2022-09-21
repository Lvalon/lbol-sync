using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character.DreamServants;

[UsedImplicitly]
public sealed class DreamAya : EnemyUnit
{
	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<DreamServant>(this));
		React(new ApplyStatusEffectAction<FastAttack>(this, 20));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return AttackMove(GetMove(1), Gun1, Damage1, 2);
	}
}
