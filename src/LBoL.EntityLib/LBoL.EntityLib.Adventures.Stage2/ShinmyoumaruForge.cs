using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

[AdventureInfo(WeighterType = typeof(ShinmyoumaruForgeWeighter))]
public sealed class ShinmyoumaruForge : Adventure
{
	private class ShinmyoumaruForgeWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.BaseDeck.Count((Card c) => c.IsBasic) > 0) ? 1 : 0;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		int num = GameRun.Player.MaxHp / 4;
		storage.SetValue("$loseMax", num);
		bool boolValue = GameRun.BaseDeck.Count((Card c) => c.CanUpgrade && c.IsBasic) > 0;
		storage.SetValue("$hasUpgradableBasics", boolValue);
		bool boolValue2 = GameRun.BaseDeckWithOutUnremovable.Count((Card c) => !c.IsBasic) > 0;
		storage.SetValue("$hasNonBasics", boolValue2);
	}

	[RuntimeCommand("upgradeBasic", "")]
	[UsedImplicitly]
	public IEnumerator UpgradeBasic()
	{
		List<Card> basics = GameRun.BaseDeck.Where((Card c) => c.CanUpgrade && c.IsBasic).ToList();
		for (int i = 0; i < basics.Count / 5 + 1; i++)
		{
			if (i == basics.Count / 5)
			{
				List<Card> list = new List<Card>();
				for (int num = 0; num < basics.Count % 5; num++)
				{
					list.Add(basics[i * 5 + num]);
				}
				GameRun.UpgradeDeckCards(list, triggerVisual: true);
				yield return new WaitForSeconds(2f);
			}
			else
			{
				List<Card> list2 = new List<Card>();
				for (int num2 = 0; num2 < 5; num2++)
				{
					list2.Add(basics[i * 5 + num2]);
				}
				GameRun.UpgradeDeckCards(list2, triggerVisual: true);
				yield return new WaitForSeconds(2f);
			}
		}
	}

	[RuntimeCommand("removeNonBasic", "")]
	[UsedImplicitly]
	public IEnumerator RemoveNonBasic(string description, bool canCancel = false)
	{
		List<Card> cards = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => !c.IsBasic).ToList();
		RemoveCardInteraction interaction = new RemoveCardInteraction(cards)
		{
			CanCancel = canCancel,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		if (!interaction.IsCanceled)
		{
			GameRun.RemoveDeckCards(new Card[1] { interaction.SelectedCard }, triggerVisual: true);
		}
	}

	[RuntimeCommand("replaceBasic", "")]
	[UsedImplicitly]
	public IEnumerator ReplaceBasic()
	{
		List<Card> list = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.IsBasic).ToList();
		Card[] cardsMorph = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), list.Count);
		GameRun.RemoveDeckCards(list);
		for (int i = 0; i < cardsMorph.Length / 5 + 1; i++)
		{
			if (i == cardsMorph.Length / 5)
			{
				List<Card> list2 = new List<Card>();
				for (int num = 0; num < cardsMorph.Length % 5; num++)
				{
					list2.Add(cardsMorph[i * 5 + num]);
				}
				Card[] cards = list2.ToArray();
				GameRun.AddDeckCards(cards, triggerVisual: true);
				yield return new WaitForSeconds(2f);
			}
			else
			{
				List<Card> list3 = new List<Card>();
				for (int num2 = 0; num2 < 5; num2++)
				{
					list3.Add(cardsMorph[i * 5 + num2]);
				}
				Card[] cards2 = list3.ToArray();
				GameRun.AddDeckCards(cards2, triggerVisual: true);
				yield return new WaitForSeconds(2f);
			}
		}
	}
}
