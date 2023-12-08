using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.GapOptions;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Saiqianxiang : Exhibit
{
	protected override void OnGain(PlayerUnit player)
	{
		GameRun.GainMoney(Value2, triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Entity,
			Source = this
		});
	}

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
	}
}
