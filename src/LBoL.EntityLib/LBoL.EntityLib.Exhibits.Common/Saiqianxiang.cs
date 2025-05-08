using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.GapOptions;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3)]
public sealed class Saiqianxiang : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.GapOptionsGenerating, (StationEventArgs args) =>
		{
			NotifyActivating();
			GapStation gapStation = (GapStation)args.Station;
			GetMoney getMoney = Library.CreateGapOption<GetMoney>();
			getMoney.Value = Value1;
			gapStation.GapOptions.Add(getMoney);
		});
		GameRun.RewardCardAbandonMoney += Value2;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.RewardCardAbandonMoney -= Value2;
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
