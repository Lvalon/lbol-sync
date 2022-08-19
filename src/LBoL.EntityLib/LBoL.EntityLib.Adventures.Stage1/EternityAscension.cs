using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(EternityAscensionWeighter))]
public sealed class EternityAscension : Adventure
{
	private class EternityAscensionWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.BaseDeck.Count((Card c) => c.CanUpgrade) > 0 && gameRun.BaseDeck.Count > 1)
			{
				return 1f;
			}
			return 0f;
		}
	}

	[UsedImplicitly]
	[RuntimeCommand("morphCards", "")]
	public IEnumerator MorphCards(string description)
	{
		List<Card> deck = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.CardType != CardType.Misfortune && c.CardType != CardType.Status).ToList();
		int count = Math.Min(deck.Count, 2);
		if (count == 0)
		{
			yield return null;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(count, count, deck)
		{
			CanCancel = false,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
		GameRun.RemoveDeckCards(selectedCards, triggerVisual: true);
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(new RarityWeightTable(1f, 0.6f, 0.06f, 0f), OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), 2);
		Storage.SetValue("$card1", array[0].Id);
		Storage.SetValue("$card2", array[1].Id);
	}
}
