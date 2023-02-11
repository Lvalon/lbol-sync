using System;
using System.Collections;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Dialogs;
using LBoL.EntityLib.Cards.Other.Adventure;
using UnityEngine;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared23;

public sealed class NarumiOfferCard : Adventure
{
	private const int MaxhpCommon = 1;

	private const int MaxhpUncommon = 5;

	private const int MaxhpRare = 10;

	private const int HealPercentageUncommon = 30;

	protected override void InitVariables(IVariableStorage storage)
	{
		storage.SetValue("$maxhpCommon", 1f);
		storage.SetValue("$maxhpUncommon", 5f);
		storage.SetValue("$maxhpRare", 10f);
		storage.SetValue("$healPercentageUncommon", 30f);
	}

	[RuntimeCommand("offerDeckCard", "")]
	[UsedImplicitly]
	public IEnumerator OfferDeckCard(string description)
	{
		RemoveCardInteraction interaction = new RemoveCardInteraction(GameRun.BaseDeckWithOutUnremovable)
		{
			CanCancel = false,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		Card selectedCard = interaction.SelectedCard;
		GameRun.RemoveDeckCards(new Card[1] { selectedCard }, triggerVisual: true);
		if (selectedCard is ArtificialJewellery && GameRun.IsAutoSeed && GameRun.JadeBox.Empty())
		{
			GameRun.AchievementHandler.UnlockAchievement(AchievementKey.NarumiAdventure);
		}
		if (interaction.SelectedCard.CardType == CardType.Misfortune)
		{
			Storage.SetValue("$target", "Misfortune");
			yield break;
		}
		DialogStorage storage = Storage;
		storage.SetValue("$target", interaction.SelectedCard.Config.Rarity switch
		{
			Rarity.Common => "Common", 
			Rarity.Uncommon => "Uncommon", 
			Rarity.Rare => "Rare", 
			_ => throw new ArgumentOutOfRangeException(), 
		});
	}

	[RuntimeCommand("cotinueCommon", "")]
	[UsedImplicitly]
	public void CotinueCommon()
	{
		GameRun.GainMaxHp(1);
	}

	[RuntimeCommand("cotinueUncommon", "")]
	[UsedImplicitly]
	public void CotinueUncommon()
	{
		GameRun.GainMaxHp(5, triggerVisual: false);
		GameRun.Heal(Mathf.RoundToInt((float)(GameRun.Player.MaxHp * 30) / 100f));
	}

	[RuntimeCommand("cotinueRare", "")]
	[UsedImplicitly]
	public void CotinueRare()
	{
		GameRun.GainMaxHp(10, triggerVisual: false);
		GameRun.HealToMaxHp();
	}
}
