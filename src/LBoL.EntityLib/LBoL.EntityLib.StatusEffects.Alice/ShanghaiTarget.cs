using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Alice;

[UsedImplicitly]
public sealed class ShanghaiTarget : StatusEffect
{
	protected override void OnAdding(Unit unit)
	{
		foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
		{
			if (allAliveEnemy != unit)
			{
				ShanghaiTarget statusEffect = allAliveEnemy.GetStatusEffect<ShanghaiTarget>();
				if (statusEffect != null)
				{
					React(new RemoveStatusEffectAction(statusEffect));
				}
			}
		}
	}
}
