using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3, ExpireStationLevel = 9)]
public sealed class JudaShaozi : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.DeckCardsAdded, (CardsEventArgs args) =>
		{
			int num = args.Cards.Count((Card card) => card.CardType == CardType.Misfortune);
			if (num > 0)
			{
				NotifyActivating();
				GameRun.GainMaxHp(num * Value1);
			}
		});
	}
}
