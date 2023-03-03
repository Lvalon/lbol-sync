using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

public sealed class JingjieGanzhiyi : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.TrueEndingProviders.Add(this);
		if (player.HasExhibit<WaijieYanshuang>())
		{
			player.GetExhibit<WaijieYanshuang>().Counter++;
		}
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.TrueEndingProviders.Remove(this);
	}
}
