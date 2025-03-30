using System;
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
public sealed class KoishiDrawTopCards : Card
{
	[UsedImplicitly]
	public int DrawCount => Math.Max(0, Value1 - 1);

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		if (Battle.BattleShouldEnd || Battle.DrawZone.Count <= 0)
		{
			yield break;
		}
		List<Card> cards = Battle.DrawZone.Take(Value1).ToList();
		if (cards.Count <= 0)
		{
			yield break;
		}
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(cards)
		{
			Source = this
		};
		yield return new InteractionAction(interaction);
		Card selectedCard = interaction.SelectedCard;
		cards.Remove(selectedCard);
		if (cards.Count <= 0)
		{
			yield break;
		}
		foreach (Card item in cards)
		{
			if (item.Zone == CardZone.Draw)
			{
				yield return new MoveCardAction(item, CardZone.Hand);
			}
		}
	}
}
