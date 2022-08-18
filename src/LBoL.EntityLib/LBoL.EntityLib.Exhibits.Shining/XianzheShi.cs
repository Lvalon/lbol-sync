using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class XianzheShi : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.RewardCardAbandonMoney += Value1;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.RewardCardAbandonMoney -= Value1;
	}
}
