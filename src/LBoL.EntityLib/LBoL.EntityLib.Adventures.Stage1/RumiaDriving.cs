using System;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(RumiaDrivingWeighter))]
public sealed class RumiaDriving : Adventure
{
	private class RumiaDrivingWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Player.Power >= 40) ? 1 : 0;
		}
	}

	[RuntimeCommand("damageByRumia", "")]
	[UsedImplicitly]
	public void DamageByRumia(int damage)
	{
		GameRun.Damage(damage, DamageType.HpLose, isSelf: false, triggerVisual: true, this);
		if (GameRun.Player.IsDead)
		{
			GameRun.AchievementHandler.UnlockAchievement(AchievementKey.RumiaAdventure);
		}
	}
}
