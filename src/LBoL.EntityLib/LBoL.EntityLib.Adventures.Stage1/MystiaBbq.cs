using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(MystiaBbqWeighter))]
public sealed class MystiaBbq : Adventure
{
	private class MystiaBbqWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Player.MaxHp - gameRun.Player.Hp >= 20 || gameRun.Player.Power < gameRun.Player.MaxPower) ? 1 : 0;
		}
	}

	[RuntimeCommand("commitPay", "")]
	[UsedImplicitly]
	public void CommitPay()
	{
		GameRun.AchievementHandler.IncreaseStats(ProfileStatsKey.PayMoney);
	}

	[RuntimeCommand("commitCrime", "")]
	[UsedImplicitly]
	public void CommitCrime()
	{
		GameRun.ExtraFlags.Add("MystiaSin");
	}
}
