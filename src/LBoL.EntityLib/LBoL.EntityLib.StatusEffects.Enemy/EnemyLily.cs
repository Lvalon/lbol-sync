using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class EnemyLily : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		React(PerformAction.Sfx("FairySupport"));
		React(PerformAction.Effect(Owner, "LilyFairy"));
	}
}
