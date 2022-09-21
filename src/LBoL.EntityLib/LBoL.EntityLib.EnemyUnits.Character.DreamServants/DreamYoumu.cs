using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character.DreamServants;

[UsedImplicitly]
public sealed class DreamYoumu : EnemyUnit
{
	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<DreamServant>(this));
		React(new ApplyStatusEffectAction<LouguanJianSe>(this, 1));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return AttackMove(GetSpellCardName(null, 0), Gun1, Damage1, 3, isAccuracy: false, multiGun: true);
	}
}
