using System.Collections.Generic;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core.Stations;

public class BossStation : BattleStation
{
	public override StationType Type => StationType.Boss;

	public string BossId { get; internal set; }

	public Exhibit[] BossRewards { get; internal set; }

	public void GenerateBossRewards()
	{
		BossRewards = Stage.GetBossExhibits();
	}

	public override void GenerateRewards()
	{
		List<StationReward> rewards = Rewards;
		if (rewards != null && rewards.Count > 0)
		{
			Debug.LogError("GenerateRewards invoked while already has rewards");
		}
		int money = GameRun.StationRng.NextInt(GlobalConfig.BossStationMoney[0], GlobalConfig.BossStationMoney[1]);
		int money2 = GameRun.ModifyMoneyReward(money);
		AddRewards(StationReward.CreateMoney(money2), Stage.GetBossCardReward());
		GameRun.StationRewardGenerating.Execute(new StationEventArgs
		{
			Station = this,
			CanCancel = false
		});
	}

	public override EnemyGroupEntry GetEnemyGroupEntry()
	{
		return Stage.GetBoss();
	}
}
