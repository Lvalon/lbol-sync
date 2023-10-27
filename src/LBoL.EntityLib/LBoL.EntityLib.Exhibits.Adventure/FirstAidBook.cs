using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class FirstAidBook : ShiningExhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int removeBadCardForbidden = gameRun.RemoveBadCardForbidden + 1;
		gameRun.RemoveBadCardForbidden = removeBadCardForbidden;
	}

	protected override void OnRemoved(PlayerUnit player)
	{
		GameRunController gameRun = GameRun;
		int removeBadCardForbidden = gameRun.RemoveBadCardForbidden - 1;
		gameRun.RemoveBadCardForbidden = removeBadCardForbidden;
	}
}
