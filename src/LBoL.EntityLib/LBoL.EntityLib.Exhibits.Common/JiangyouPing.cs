using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3, ExpireStationLevel = 9)]
public sealed class JiangyouPing : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.StationEntered, (StationEventArgs args) =>
		{
			if (args.Station.Type == StationType.Shop)
			{
				NotifyActivating();
				GameRun.Heal(Value1, triggerVisual: true, "JiangyouPing");
				GameRun.GainPower(Value2);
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
