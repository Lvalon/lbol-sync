using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Zixingche : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckAttackCardFlag = gameRun.UpgradeNewDeckAttackCardFlag + 1;
		gameRun.UpgradeNewDeckAttackCardFlag = upgradeNewDeckAttackCardFlag;
	}

	protected override void OnEnterBattle()
	{
		Blackout = true;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckAttackCardFlag = gameRun.UpgradeNewDeckAttackCardFlag - 1;
		gameRun.UpgradeNewDeckAttackCardFlag = upgradeNewDeckAttackCardFlag;
	}

	protected override void OnLeaveBattle()
	{
		Blackout = false;
	}
}
