using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Laiwating : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.VulnerableExtraPercentage += Value1;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.VulnerableExtraPercentage -= Value1;
	}
}
