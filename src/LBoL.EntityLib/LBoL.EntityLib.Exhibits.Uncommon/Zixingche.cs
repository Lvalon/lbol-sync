using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class Zixingche : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckAttackCardFlag = gameRun.UpgradeNewDeckAttackCardFlag + 1;
		gameRun.UpgradeNewDeckAttackCardFlag = upgradeNewDeckAttackCardFlag;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckAttackCardFlag = gameRun.UpgradeNewDeckAttackCardFlag - 1;
		gameRun.UpgradeNewDeckAttackCardFlag = upgradeNewDeckAttackCardFlag;
	}
}
