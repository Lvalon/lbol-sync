using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Rare;

[UsedImplicitly]
public sealed class Yashemao : Exhibit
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
