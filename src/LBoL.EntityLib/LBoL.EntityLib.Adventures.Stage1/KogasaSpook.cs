using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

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

	protected override void InitVariables(IVariableStorage storage)
	{
		XiaosanJingxia xiaosanJingxia = LBoL.Core.Library.CreateCard<XiaosanJingxia>();
		storage.SetValue("$jingXia", xiaosanJingxia.Id);
		storage.SetValue("$jingXiaName", xiaosanJingxia.Name);
	}

	[UsedImplicitly]
	[RuntimeCommand("kogasaUpgrade", "")]
	public IEnumerator KogasaUpgrade(string description)
	{
		List<Card> deck = GameRun.BaseDeckWithOutUnremovable.Where((Card c) => c.CanUpgrade).ToList();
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
		GameRun.UpgradeDeckCards(selectedCards, triggerVisual: true);
	}
}
