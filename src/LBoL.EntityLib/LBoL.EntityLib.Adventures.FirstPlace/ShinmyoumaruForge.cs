using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.FirstPlace;

[AdventureInfo(WeighterType = typeof(ShinmyoumaruForgeWeighter))]
public sealed class ShinmyoumaruForge : Adventure
{
	private class ShinmyoumaruForgeWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.BaseDeck.Count((Card c) => c.IsBasic) <= 0 || gameRun.Player.MaxHp < 10)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private const int UpgradeCount = 5;

	private const int ReplaceCount = 3;

	private const float LoseRatio = 0.2f;

	protected override void InitVariables(IVariableStorage storage)
	{
		bool boolValue = GameRun.BaseDeck.Count((Card c) => c.CanUpgrade && c.IsBasic) > 0;
		storage.SetValue("$hasUpgradableBasics", boolValue);
		storage.SetValue("$upgradeCount", 5f);
		bool boolValue2 = GameRun.BaseDeckRemovable.Count((Card c) => !c.IsBasic) > 0;
		storage.SetValue("$hasNonBasics", boolValue2);
		storage.SetValue("$replaceCount", 3f);
		bool boolValue3 = GameRun.BaseDeck.Count((Card c) => c.IsBasic) > 0;
		storage.SetValue("$hasBasics", boolValue3);
		int num = Mathf.FloorToInt((float)GameRun.Player.MaxHp * 0.2f);
		storage.SetValue("$loseMax", num);
	}

	[RuntimeCommand("upgradeBasic", "")]
	[UsedImplicitly]
	public IEnumerator UpgradeBasic(string description)
	{
		List<Card> list = GameRun.BaseDeck.Where((Card c) => c.CanUpgrade && c.IsBasic).ToList();
		int num = Math.Min(list.Count, 5);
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
			yield return new WaitForSeconds(1f);
		}
	}

	[RuntimeCommand("removeNonBasic", "")]
	[UsedImplicitly]
	public IEnumerator RemoveNonBasic(string description, bool canCancel = false)
	{
		List<Card> cards = GameRun.BaseDeckRemovable.Where((Card c) => !c.IsBasic).ToList();
		RemoveCardInteraction interaction = new RemoveCardInteraction(cards)
		{
			CanCancel = canCancel,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			GameRun.RemoveDeckCards(new Card[1] { interaction.SelectedCard });
		}
	}

	[RuntimeCommand("replaceBasic", "")]
	[UsedImplicitly]
	public IEnumerator ReplaceBasic(string description)
	{
		List<Card> list = GameRun.BaseDeck.Where((Card c) => c.IsBasic).ToList();
		int num = Math.Min(list.Count, 3);
		if (num == 0)
		{
			yield break;
		}
		SelectCardInteraction interaction = new SelectCardInteraction(num, num, list)
		{
			CanCancel = false,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		IReadOnlyList<Card> selectedCards = interaction.SelectedCards;
		if (selectedCards.Count <= 0)
		{
			yield break;
		}
		GameRun.RemoveDeckCards(selectedCards, triggerVisual: false);
		List<Card> list2 = new List<Card>();
		foreach (Card card in selectedCards)
		{
			Card card2 = GameRun.RollCard(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), applyFactors: false, battleRolling: false, (CardConfig config) => config.Type == card.CardType);
			if (card.IsUpgraded && card2.CanUpgrade)
			{
				card2.Upgrade();
			}
			list2.Add(card2);
		}
		GameRun.AddDeckCards(list2, triggerVisual: true);
		yield return new WaitForSeconds(2f);
	}
}
