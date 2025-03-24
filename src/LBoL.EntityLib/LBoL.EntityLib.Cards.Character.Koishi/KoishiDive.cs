using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Cards.Character.Koishi;

[UsedImplicitly]
public sealed class KoishiDive : Card
{
	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		yield return new DreamCardsAction(Value1);
		List<Card> list = Battle.DiscardZone.Where((Card card2) => card2.IsDreamCard).ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(0, Value2, list)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		if (interaction.SelectedCards.Count <= 0)
		{
			yield break;
		}
		foreach (Card card in interaction.SelectedCards)
		{
			yield return new MoveCardAction(card, CardZone.Hand);
			card.IsDreamCard = false;
		}
	}
}
