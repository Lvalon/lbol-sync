using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class PhoneBillSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		if (unit is EnemyUnit enemyUnit)
		{
			HandleOwnerEvent(enemyUnit.EnemyPointGenerating, (DieEventArgs args) =>
			{
				args.Money += Count;
			});
		}
	}
}
