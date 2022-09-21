using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character.DreamServants;

[UsedImplicitly]
public sealed class DreamJunko : EnemyUnit
{
	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<DreamServant>(this));
		React(new ApplyStatusEffectAction<JunkoPurify>(this, 1));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return AttackMove(GetSpellCardName(null, 1), Gun1, Damage1, 6, isAccuracy: false, multiGun: false, withSpell: true);
	}
}
