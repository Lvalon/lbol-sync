using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Neutral.Black;

[UsedImplicitly]
public sealed class SijiCard : Card
{
	public override Interaction Precondition()
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		if (list.Count <= 0)
		{
			return null;
		}
		return new SelectHandInteraction(1, 1, list);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card card = ((SelectHandInteraction)precondition)?.SelectedCards[0];
		if (card == null)
		{
			yield break;
		}
		CardType cardType = card.CardType;
		if (cardType == CardType.Status || cardType == CardType.Misfortune)
		{
			yield return new ExileCardAction(card);
			yield break;
		}
		card.DecreaseBaseCost(Mana);
		if (!card.IsRetain && !card.Summoned)
		{
			card.IsTempRetain = true;
		}
	}
}
