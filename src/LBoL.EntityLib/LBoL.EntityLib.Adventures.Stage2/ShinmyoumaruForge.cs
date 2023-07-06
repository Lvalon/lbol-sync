using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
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

	private const float LoseRatio = 0.5f;

	protected override void InitVariables(IVariableStorage storage)
	{
		int num = Mathf.FloorToInt((float)GameRun.Player.MaxHp * 0.5f);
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
		if (GameRun.BaseDeck.Any((Card c) => c.CanUpgrade && c.IsBasic && c.CardType != CardType.Defense && c.CardType != CardType.Attack))
		{
			Debug.LogError("有一张基础牌不是攻防牌，这不符合针妙丸事件制作时的情况。");
		}
		List<Card> list = GameRun.BaseDeck.Where((Card c) => c.CanUpgrade && c.IsBasic && c.CardType == CardType.Attack).ToList();
		List<Card> def = GameRun.BaseDeck.Where((Card c) => c.CanUpgrade && c.IsBasic && c.CardType == CardType.Defense).ToList();
		if (list.Count > 0)
		{
			GameRun.UpgradeDeckCards(list, triggerVisual: true);
			yield return new WaitForSeconds(1.5f);
		}
		if (def.Count > 0)
		{
			GameRun.UpgradeDeckCards(def, triggerVisual: true);
			yield return new WaitForSeconds(1.5f);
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
			GameRun.RemoveDeckCards(new Card[1] { interaction.SelectedCard });
		}
	}

	[RuntimeCommand("replaceBasic", "")]
	[UsedImplicitly]
	public IEnumerator ReplaceBasic()
	{
		if (GameRun.BaseDeck.Any((Card c) => c.CanUpgrade && c.IsBasic && c.CardType != CardType.Defense && c.CardType != CardType.Attack))
		{
			Debug.LogError("有一张基础牌不是攻防牌，这不符合针妙丸事件制作时的情况。");
		}
		List<Card> list = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.IsBasic && c.CardType == CardType.Attack).ToList();
		List<Card> oldDef = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.IsBasic && c.CardType == CardType.Defense).ToList();
		GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), list.Count);
		GameRun.RemoveDeckCards(list.Concat(oldDef), triggerVisual: false);
		if (list.Count > 0)
		{
			List<Card> list2 = new List<Card>();
			for (int num = 0; num < list.Count; num++)
			{
				list2.Add(GameRun.RollCard(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), applyFactors: false, (CardConfig config) => config.Type == CardType.Attack));
			}
			GameRun.AddDeckCards(list2, triggerVisual: true);
			yield return new WaitForSeconds(2.5f);
		}
		if (oldDef.Count <= 0)
		{
			yield break;
		}
		List<Card> list3 = new List<Card>();
		for (int num2 = 0; num2 < oldDef.Count; num2++)
		{
			list3.Add(GameRun.RollCard(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot), applyFactors: false, (CardConfig config) => config.Type == CardType.Defense));
		}
		GameRun.AddDeckCards(list3, triggerVisual: true);
		yield return new WaitForSeconds(2.5f);
	}
}
