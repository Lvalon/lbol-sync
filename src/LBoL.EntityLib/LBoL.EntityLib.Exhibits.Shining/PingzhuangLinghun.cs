using JetBrains.Annotations;
using LBoL.Core;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class PingzhuangLinghun : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		HandleBattleEvent(Battle.EnemyPointGenerating, (DieEventArgs args) =>
		{
			NotifyActivating();
			args.Money += Value1 * args.Power;
			args.Power = 0;
		});
	}
}
