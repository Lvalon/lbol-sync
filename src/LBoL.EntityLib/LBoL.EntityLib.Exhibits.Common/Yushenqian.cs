using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Yushenqian : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.AdditionalRewardCardCount += Value1;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.AdditionalRewardCardCount -= Value1;
	}
}
