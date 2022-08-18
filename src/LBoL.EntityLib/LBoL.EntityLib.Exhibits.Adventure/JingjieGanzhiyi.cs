using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class JingjieGanzhiyi : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.TrueEndingProviders.Add(this);
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.TrueEndingProviders.Remove(this);
	}
}
