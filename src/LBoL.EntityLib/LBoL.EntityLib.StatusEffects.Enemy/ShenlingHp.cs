using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class ShenlingHp : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		if (unit is EnemyUnit enemyUnit)
		{
			HandleOwnerEvent(enemyUnit.Died, OnEnemyDied);
		}
	}

	private void OnEnemyDied(DieEventArgs args)
	{
		GameRun.GainMaxHp(Level);
	}
}
