using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
[ExhibitInfo(ExpireStageLevel = 3, ExpireStationLevel = 9)]
public sealed class ChuRenou : Exhibit
{
	protected override void OnAdded(PlayerUnit player)
	{
		HandleGameRunEvent(GameRun.DeckCardsAdding, (CardsEventArgs args) =>
		{
			if (Counter != 0)
			{
				Card[] cards = args.Cards;
				if (cards.Count((Card card2) => card2.CardType == CardType.Misfortune) > 0)
				{
					List<Card> list = new List<Card>();
					Card[] array = cards;
					foreach (Card card in array)
					{
						if (card.CardType == CardType.Misfortune && Counter > 0)
						{
							int counter = Counter - 1;
							Counter = counter;
							if (Counter == 0)
							{
								IsPermanentBlackout = true;
								Blackout = true;
							}
						}
						else
						{
							list.Add(card);
						}
					}
					NotifyActivating();
					args.Cards = list.ToArray();
				}
			}
		});
	}
}
