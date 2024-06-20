using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class ColdHeartedSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.TurnEnded, (UnitEventArgs _) =>
		{
			React(new RemoveStatusEffectAction(this));
		});
	}
}
