using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3, ExpireStationLevel = 9)]
public sealed class JimuWanju : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationRewardGenerating, (StationEventArgs args) =>
		{
			Station station = args.Station;
			if (station.Type == StationType.Enemy)
			{
				NotifyActivating();
				station.Rewards.Add(station.Stage.GetEnemyCardReward());
			}
		});
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
