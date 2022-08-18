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

namespace LBoL.EntityLib.Cards.Character.Sakuya;

[UsedImplicitly]
public sealed class USakuyaUW1 : Card
{
	private int exchanged;

	protected override IEnumerable<BattleAction> Actions(UnitSelector selector, ManaGroup consumingMana, Interaction precondition)
	{
		List<Card> list = Battle.HandZone.Where((Card hand) => hand != this).ToList();
		int num = SynergyAmount(consumingMana, ManaColor.White) + 1;
		if (list.Count > 0)
		{
			SelectCardInteraction selectHandInteraction = new SelectCardInteraction(Math.Min(list.Count, num), num, list)
			{
				Source = this
			};
			yield return new InteractionAction(selectHandInteraction);
			exchanged = selectHandInteraction.SelectedCards.Count;
			foreach (Card selectedCard in selectHandInteraction.SelectedCards)
			{
				yield return new ExileCardAction(selectedCard);
			}
		}
		yield return new DrawManyCardAction(exchanged);
		exchanged = 0;
		if (SynergyAmount(consumingMana, ManaColor.Blue) > 0)
		{
			yield return new GainManaAction(Mana * SynergyAmount(consumingMana, ManaColor.Blue));
		}
	}
}
