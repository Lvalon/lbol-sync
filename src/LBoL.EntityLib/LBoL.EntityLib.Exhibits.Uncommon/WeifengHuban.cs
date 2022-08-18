using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Uncommon;

[UsedImplicitly]
public sealed class WeifengHuban : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.ExtraPowerLowerbound += Value1;
		GameRun.ExtraPowerUpperbound += Value2;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.ExtraPowerLowerbound -= Value1;
		GameRun.ExtraPowerUpperbound -= Value2;
	}
}
