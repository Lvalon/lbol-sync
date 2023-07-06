using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.Exhibits;

[UsedImplicitly]
public sealed class YichuiPiao : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int yichuiPiaoFlag = gameRun.YichuiPiaoFlag + 1;
		gameRun.YichuiPiaoFlag = yichuiPiaoFlag;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int yichuiPiaoFlag = gameRun.YichuiPiaoFlag - 1;
		gameRun.YichuiPiaoFlag = yichuiPiaoFlag;
	}
}
