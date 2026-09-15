using System.Collections.Generic;
using System.Linq;
using LBoL.Core.SaveData;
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
		float num = GameRun.GameRunEventRng.NextInt(GlobalConfig.BossStationMoney[0], GlobalConfig.BossStationMoney[1]);
		if (GameRun.Puzzles.HasFlag(PuzzleFlag.LowStageRegen))
		{
			num *= 0.5f;
		}
		int money = GameRun.ModifyMoneyReward(num);
		AddRewards(StationReward.CreateMoney(money), Stage.GetBossCardReward());
		int level = Stage.Level;
		if ((level == 1 || level == 2) && GameRun.BaseDeckInBossRemoveReward.Any())
		{
			AddReward(StationReward.CreateRemoveCard());
		}
		GameRun.StationRewardGenerating.Execute(new StationEventArgs
		{
			Station = this,
			CanCancel = false
		});
	}

	protected override EnemyGroupEntry GetEnemyGroupEntry()
	{
		return Stage.GetBoss();
	}

	internal override StationRecord GenerateRecord()
	{
		return new StationRecord
		{
			Type = StationType.Boss,
			EnemyGroup = EnemyGroupEntry.Id,
			RewardsReplaceWithMoney = RewardsReplaceWithMoney
		};
	}
}
