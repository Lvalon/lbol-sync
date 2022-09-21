using System;
using System.Collections;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;

namespace LBoL.EntityLib.Adventures.Stage2;

public sealed class SatoriCounseling : Adventure
{
	private Card[] pills;

	public ManaGroup Convert2MonoColor(ManaGroup mana, ManaColor color)
	{
		ManaGroup result = ManaGroup.Anys(0);
		result.SetValue(color, (short)(mana[color] + mana.Philosophy));
		result.SetValue(ManaColor.Colorless, (short)(mana.Amount - result.Amount));
		return result;
	}

	private int Revert(int isWhat)
	{
		return isWhat switch
		{
			0 => 1, 
			1 => 0, 
			_ => 0, 
		};
	}

	[RuntimeCommand("library", "")]
	[UsedImplicitly]
	public IEnumerator Library(string description)
	{
		Card[] cards = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(new RarityWeightTable(1.5f, 1f, 0f, 0f), OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), 20);
		SelectCardInteraction interaction = new SelectCardInteraction(1, 1, cards)
		{
			CanCancel = false,
			Description = description
		};
		yield return GameRun.InteractionViewer.View(interaction);
		Card card = interaction.SelectedCards[0];
		Storage.SetValue("$pill", card.Id);
		Storage.SetValue("$pillName", card.Name);
	}

	[RuntimeCommand("analyse", "")]
	[UsedImplicitly]
	public void Analyse(int isPlayer, int isCombat, int isColorful)
	{
		ManaGroup value = GameRun.BaseMana;
		if (isColorful == 0)
		{
			value = Convert2MonoColor(GameRun.BaseMana, GameRun.BaseMana.MaxTrivialColor);
		}
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, new OwnerWeightTable(isPlayer, Revert(isPlayer), 0f, Revert(isPlayer)), new CardTypeWeightTable(isCombat, isCombat, Revert(isCombat), Revert(isCombat), 0f, 0f, 0f)), 1, value, colorLimit: true, applyFactors: true, ensureCount: false, (isColorful > 0) ? ((Predicate<CardConfig>)((CardConfig config) => config.Colors.Count > 1)) : ((Predicate<CardConfig>)((CardConfig config) => config.Colors.Count <= 1)));
		if (array.Length < 1)
		{
			Storage.SetValue("$noPill", boolValue: true);
			Card[] array2 = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyUncommon, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), 1);
			Storage.SetValue("$rarePill", array2[0].Id);
			Storage.SetValue("$rarePillName", array2[0].Name);
			List<Card> list = new List<Card>();
			if (list == null)
			{
				throw new ArgumentNullException("pillList");
			}
			Card[] array3 = array2;
			for (int num = 0; num < array3.Length; num++)
			{
				array3[num].Upgrade();
			}
			list.AddRange(array2);
			list.AddRange(array2);
			pills = list.ToArray();
		}
		else
		{
			Storage.SetValue("$rarePill", array[0].Id);
			Storage.SetValue("$rarePillName", array[0].Name);
			List<Card> list2 = new List<Card>();
			if (list2 == null)
			{
				throw new ArgumentNullException("pillList");
			}
			Card[] array3 = array;
			for (int num = 0; num < array3.Length; num++)
			{
				array3[num].Upgrade();
			}
			list2.AddRange(array);
			list2.AddRange(array);
			pills = list2.ToArray();
		}
	}

	[RuntimeCommand("gainPills", "")]
	[UsedImplicitly]
	public void GainPills()
	{
		GameRun.AddDeckCards(pills, triggerVisual: true);
	}
}
