using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.GapOptions;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3)]
public sealed class ShoushiYubi : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.GapOptionsGenerating, (StationEventArgs args) =>
		{
			NotifyActivating();
			((GapStation)args.Station).GapOptions.Add(Library.CreateGapOption<RemoveCard>());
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
