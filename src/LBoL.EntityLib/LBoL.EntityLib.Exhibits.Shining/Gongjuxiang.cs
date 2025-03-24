using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Gongjuxiang : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationRewardGenerating, (StationEventArgs args) =>
		{
			Station station = args.Station;
			if (Counter == 0)
			{
				NotifyActivating();
				Card card = station.Stage.GetShopToolCards(1)[0];
				station.Rewards.Add(StationReward.CreateToolCard(card));
			}
		});
	}

	protected override void OnLeaveBattle()
	{
		if (Counter == 0)
		{
			Active = false;
		}
		Counter = (Counter + 1) % Value1;
		if (Counter == 1)
		{
			Active = true;
		}
	}
}
