using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Cirno;

[UsedImplicitly]
public sealed class CirnoEcho : Card
{
	public override Interaction Precondition()
	{
		IReadOnlyList<Card> discardZone = Battle.DiscardZone;
		if (discardZone.Count <= 0)
		{
			return null;
		}
		return new SelectCardInteraction(Value1, Value1, discardZone);
	}

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		Card card = ((SelectCardInteraction)precondition)?.SelectedCards.FirstOrDefault();
		if (card != null)
		{
			if (!card.IsCopy && card.CardType != CardType.Tool)
			{
				card.IsEcho = true;
			}
			yield return new MoveCardAction(card, CardZone.Hand);
		}
	}
}
