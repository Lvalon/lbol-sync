using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Adventures.Stage3;

public sealed class SatoriCounseling : Adventure
{
	private Card _payedPill;

	[RuntimeCommand("library", "")]
	[UsedImplicitly]
	public IEnumerator Library(string description)
	{
		Card[] cards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(new RarityWeightTable(1f, 0.8f, 0f, 0f), OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 20);
		GameRun.UpgradeNewDeckCardOnFlags(cards);
		SelectCardInteraction interaction = new SelectCardInteraction(1, 1, cards)
		{
			CanCancel = false,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		Card card = interaction.SelectedCards[0];
		Storage.SetValue("$pill", card.Id);
	}

	[RuntimeCommand("analyse", "")]
	[UsedImplicitly]
	public IEnumerator Analyse(bool isPlayer, bool isColorful, string description)
	{
		List<Card> list = new List<Card>();
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, new OwnerWeightTable(isPlayer ? 1 : 0, (!isPlayer) ? 1 : 0, 0f, (!isPlayer) ? 1 : 0), CardTypeWeightTable.CanBeLoot), 3, applyFactors: false, battleRolling: false, isColorful ? ((Predicate<CardConfig>)((CardConfig config) => config.Colors.Count > 1)) : ((Predicate<CardConfig>)((CardConfig config) => config.Colors.Count <= 1)));
		list.AddRange(array);
		if (array.Length < 3)
		{
			Storage.SetValue("$noPill", boolValue: true);
			Card[] collection = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), 3 - array.Length);
			list.AddRange(collection);
		}
		foreach (Card item in list)
		{
			item.Upgrade();
		}
		MiniSelectCardInteraction interaction = new MiniSelectCardInteraction(list, hasSlideInAnimation: true, isAddCardToDeck: true)
		{
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		Card selectedCard = interaction.SelectedCard;
		Storage.SetValue("$pill", selectedCard.Id);
		_payedPill = selectedCard;
	}

	[RuntimeCommand("treat", "")]
	[UsedImplicitly]
	public void Treat()
	{
		GameRun.AddDeckCard(_payedPill, triggerVisual: true);
	}
}
