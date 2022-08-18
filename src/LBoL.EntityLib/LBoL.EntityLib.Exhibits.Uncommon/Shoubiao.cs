using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class Shoubiao : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckSkillCardFlag = gameRun.UpgradeNewDeckSkillCardFlag + 1;
		gameRun.UpgradeNewDeckSkillCardFlag = upgradeNewDeckSkillCardFlag;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int upgradeNewDeckSkillCardFlag = gameRun.UpgradeNewDeckSkillCardFlag - 1;
		gameRun.UpgradeNewDeckSkillCardFlag = upgradeNewDeckSkillCardFlag;
	}
}
