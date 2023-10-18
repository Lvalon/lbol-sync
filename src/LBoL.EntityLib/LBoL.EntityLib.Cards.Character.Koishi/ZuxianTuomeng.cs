using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class ZuxianTuomeng : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		Card card = Battle.HandZone.FirstOrDefault();
		if (card != null)
		{
			List<Card> cards = new List<Card>();
			for (int i = 0; i < 2; i++)
			{
				Card card2 = card.CloneBattleCard();
				card2.SetTurnCost(Mana);
				card2.IsExile = true;
				cards.Add(card2);
			}
			yield return new RemoveCardAction(card);
			yield return new AddCardsToHandAction(cards);
		}
	}
}
