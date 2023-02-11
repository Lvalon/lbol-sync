using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class PingfanDao : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.BasicAttackCardExtraDamage1 += Value1;
		GameRun.BasicAttackCardExtraDamage2 += Value2;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.BasicAttackCardExtraDamage1 -= Value1;
		GameRun.BasicAttackCardExtraDamage2 -= Value2;
	}
}
