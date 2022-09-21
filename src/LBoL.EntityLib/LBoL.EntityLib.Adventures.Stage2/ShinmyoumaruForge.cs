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
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage2;

[AdventureInfo(WeighterType = typeof(ShinmyoumaruForgeWeighter))]
public sealed class ShinmyoumaruForge : Adventure
{
	private class ShinmyoumaruForgeWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.BaseDeck.Count((Card c) => c.IsBasic) > 0)
			{
				return 1f;
			}
			return 0f;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		int num = GameRun.Player.MaxHp / 8;
		storage.SetValue("$loseMax", num);
		bool boolValue = GameRun.BaseDeck.Count((Card c) => c.CanUpgrade && c.IsBasic) > 0;
		storage.SetValue("$hasUpgradableBasics", boolValue);
		bool boolValue2 = GameRun.BaseDeckWithOutUnremovable.Count((Card c) => !c.IsBasic) > 0;
		storage.SetValue("$hasNonBasics", boolValue2);
	}

	[RuntimeCommand("upgradeBasicAtk", "")]
	[UsedImplicitly]
	public void UpgradeBasicAtk()
	{
		List<Card> cards = GameRun.BaseDeck.Where((Card c) => c.CanUpgrade && c.Config.Type == CardType.Attack && c.IsBasic).ToList();
		GameRun.UpgradeDeckCards(cards, triggerVisual: true);
	}

	[RuntimeCommand("upgradeBasicNonAtk", "")]
	[UsedImplicitly]
	public void UpgradeBasicNonAtk()
	{
		List<Card> cards = GameRun.BaseDeck.Where((Card c) => c.CanUpgrade && c.Config.Type != CardType.Attack && c.IsBasic).ToList();
		GameRun.UpgradeDeckCards(cards, triggerVisual: true);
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

	[RuntimeCommand("replaceBasicAtKs", "")]
	[UsedImplicitly]
	public void ReplaceBasicAtKs()
	{
		List<Card> list = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.Config.Type == CardType.Attack && c.IsBasic).ToList();
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), list.Count);
		GameRun.RemoveDeckCards(list);
		if (array.Length != 0)
		{
			GameRun.AddDeckCards(array, triggerVisual: true);
		}
	}

	[RuntimeCommand("replaceBasicNonAtKs", "")]
	[UsedImplicitly]
	public void ReplaceBasicNonAtKs()
	{
		List<Card> list = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.Config.Type != CardType.Attack && c.IsBasic).ToList();
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyCommon, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), list.Count);
		GameRun.RemoveDeckCards(list);
		if (array.Length != 0)
		{
			GameRun.AddDeckCards(array, triggerVisual: true);
		}
	}
}
