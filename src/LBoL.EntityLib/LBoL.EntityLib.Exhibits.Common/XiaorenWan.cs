using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class XiaorenWan : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.RewardAbandoned, (GameEventArgs _) =>
		{
			NotifyActivating();
			GameRun.GainMaxHp(Value1);
		});
	}
}
