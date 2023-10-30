using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Koishi;

public sealed class HuiguiLizhiSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.TurnEnded, (UnitEventArgs _) =>
		{
			React(new ApplyStatusEffectAction<MindPeace>(Owner));
		});
	}
}
