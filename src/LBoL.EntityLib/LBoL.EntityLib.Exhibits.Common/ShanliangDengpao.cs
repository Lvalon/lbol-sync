using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.GapOptions;
using LBoL.Core.Stations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class ShanliangDengpao : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.GapOptionsGenerating, (StationEventArgs args) =>
		{
			NotifyActivating();
			GapStation gapStation = (GapStation)args.Station;
			GetRareCard getRareCard = Library.CreateGapOption<GetRareCard>();
			getRareCard.Value = Value1;
			gapStation.GapOptions.Add(getRareCard);
		});
	}
}
