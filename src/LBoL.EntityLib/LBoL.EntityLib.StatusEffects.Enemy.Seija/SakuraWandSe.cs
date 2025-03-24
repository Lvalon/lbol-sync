using System;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class SakuraWandSe : SeijaSe
{
	protected override Type ExhibitType => typeof(SakuraWand);

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
	}
}
