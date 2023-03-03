using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

public sealed class SakuraWandSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}
}
