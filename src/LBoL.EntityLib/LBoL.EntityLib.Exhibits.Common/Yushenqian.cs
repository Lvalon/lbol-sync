using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3, ExpireStationLevel = 9)]
public sealed class Yushenqian : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.AdditionalRewardCardCount += Value1;
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.AdditionalRewardCardCount -= Value1;
	}
}
