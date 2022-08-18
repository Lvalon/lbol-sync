using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class YizangnuoWuzhi : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationRewardGenerating, (StationEventArgs args) =>
		{
			Station station = args.Station;
			if (station is EliteEnemyStation)
			{
				NotifyActivating();
				station.Rewards.Add(StationReward.CreateExhibit(station.Stage.GetEliteEnemyExhibit()));
			}
		});
	}
}
