using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class DiannaoPeijian : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.DrinkTeaAdditionalEnergy += Value1;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.DrinkTeaAdditionalEnergy -= Value1;
	}
}
