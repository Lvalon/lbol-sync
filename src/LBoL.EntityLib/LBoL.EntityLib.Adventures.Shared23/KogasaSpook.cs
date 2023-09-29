using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;

namespace LBoL.EntityLib.Adventures.Shared23;

[AdventureInfo(WeighterType = typeof(KogasaSpookWeighter))]
public sealed class KogasaSpook : Adventure
{
	private class KogasaSpookWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.BaseDeck.Count((Card c) => c.CanUpgrade) > 1) ? 1 : 0;
		}
	}

	[RuntimeCommand("kogasaUpgrade", "")]
	[UsedImplicitly]
	public IEnumerator KogasaUpgrade(string description)
	{
		List<Card> list = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.CanUpgrade).ToList();
		int num = Math.Min(list.Count, 2);
		if (num != 0)
		{
			SelectCardInteraction interaction = new SelectCardInteraction(num, num, list)
			{
				CanCancel = false,
				Description = description
			};
			yield return GameRun.InteractionViewer.View(interaction);
			IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
			GameRun.UpgradeDeckCards(selectedCards, triggerVisual: true);
		}
	}
}
