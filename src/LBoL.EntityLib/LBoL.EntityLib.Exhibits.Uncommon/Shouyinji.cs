using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class Shouyinji : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckAbilityCardFlag = gameRun.UpgradeNewDeckAbilityCardFlag + 1;
		gameRun.UpgradeNewDeckAbilityCardFlag = upgradeNewDeckAbilityCardFlag;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckAbilityCardFlag = gameRun.UpgradeNewDeckAbilityCardFlag - 1;
		gameRun.UpgradeNewDeckAbilityCardFlag = upgradeNewDeckAbilityCardFlag;
	}
}
