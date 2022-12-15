using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class SakuyaU : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.DrawCardCount += Value1;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.DrawCardCount -= Value1;
	}
}
