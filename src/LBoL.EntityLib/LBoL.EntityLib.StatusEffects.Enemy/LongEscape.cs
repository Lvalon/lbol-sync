using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class LongEscape : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		if (unit is EnemyUnit enemyUnit)
		{
			HandleOwnerEvent(enemyUnit.EnemyPointGenerating, (DieEventArgs args) =>
			{
				args.Money += Level;
			});
		}
	}
}
