using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits;

public class MythicExhibit : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		if (GameRun.Difficulty == GameDifficulty.Easy)
		{
			GameRun.TrueEndingBlockers.Add(this);
		}
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRun.TrueEndingBlockers.Remove(this);
	}
}
