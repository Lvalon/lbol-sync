using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class Laiwating : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRun.EnemyVulnerableExtraPercentage += Value1;
		GameRun.PlayerVulnerableExtraPercentage += Value2;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.EnemyVulnerableExtraPercentage -= Value1;
		GameRun.PlayerVulnerableExtraPercentage -= Value2;
	}
}
