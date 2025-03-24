using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Adventure;

[UsedImplicitly]
public sealed class FirstAidBook : Exhibit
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
		if (Battle == null || GameRun.RemoveBadCardForbidden > 0)
		{
			return;
		}
		foreach (Card item in Battle.EnumerateAllCards())
		{
			CardType cardType = item.CardType;
			if ((cardType == CardType.Misfortune || cardType == CardType.Status) && (item.Config.Keywords & Keyword.Forbidden) != Keyword.None)
			{
				item.IsForbidden = true;
			}
		}
	}
}
