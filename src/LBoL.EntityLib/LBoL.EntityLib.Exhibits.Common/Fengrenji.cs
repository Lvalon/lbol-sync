using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Fengrenji : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckDefenseCardFlag = gameRun.UpgradeNewDeckDefenseCardFlag + 1;
		gameRun.UpgradeNewDeckDefenseCardFlag = upgradeNewDeckDefenseCardFlag;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckDefenseCardFlag = gameRun.UpgradeNewDeckDefenseCardFlag - 1;
		gameRun.UpgradeNewDeckDefenseCardFlag = upgradeNewDeckDefenseCardFlag;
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
