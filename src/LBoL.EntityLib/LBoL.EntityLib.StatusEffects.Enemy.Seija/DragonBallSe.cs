using System;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.Exhibits.Seija;

namespace LBoL.EntityLib.StatusEffects.Enemy.Seija;

public sealed class DragonBallSe : SeijaSe
{
	protected override Type ExhibitType => typeof(DragonBall);

	protected override void OnAdded(Unit unit)
	{
		base.OnAdded(unit);
		React(PerformAction.Sfx("GuirenItem"));
		React(PerformAction.EffectMessage(unit, "SeijaExhibitManager", "AddExhibit", this));
		HandleOwnerEvent(Owner.Dying, OnOwnerDying);
		Highlight = true;
	}

	private void OnOwnerDying(DieEventArgs args)
	{
		if (Owner is LBoL.EntityLib.EnemyUnits.Character.Seija && GameRun.IsAutoSeed && GameRun.JadeBoxes.Empty())
		{
			GameRun.AchievementHandler.UnlockAchievement(AchievementKey.SeijaSpecial);
		}
	}
}
