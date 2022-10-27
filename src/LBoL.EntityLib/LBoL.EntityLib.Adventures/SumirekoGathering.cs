using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Exhibits.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures;

public sealed class SumirekoGathering : Adventure
{
	private Card rareCard;

	private bool hasRare;

	protected override void InitVariables(IVariableStorage storage)
	{
		IReadOnlyList<Card> baseDeck = GameRun.BaseDeck;
		storage.SetValue("$hasConsole", GameRun.Player.HasExhibit<WaijieYouxiji>());
		WaijieYouxiji waijieYouxiji = LBoL.Core.Library.CreateExhibit<WaijieYouxiji>();
		storage.SetValue("$ns", waijieYouxiji.Id);
		storage.SetValue("$nsName", waijieYouxiji.Name);
		WaijieYanshuang waijieYanshuang = LBoL.Core.Library.CreateExhibit<WaijieYanshuang>();
		storage.SetValue("$yanShuang", waijieYanshuang.Id);
		storage.SetValue("$yanShuangName", waijieYanshuang.Name);
		rareCard = baseDeck.Where((Card e) => e.Config.Rarity == Rarity.Rare && !e.Unremovable && e.CardType != CardType.Misfortune && e.CardType != CardType.Status).SampleOrDefault(GameRun.AdventureRng);
		if (rareCard != null)
		{
			hasRare = true;
			storage.SetValue("$isUpgraded", rareCard.IsUpgraded);
		}
		storage.SetValue("$hasRare", hasRare);
		CardWeightTable weightTable = new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot);
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, weightTable, 3, applyFactors: true, (rareCard != null) ? ((Predicate<CardConfig>)((CardConfig config) => config.Id != rareCard.Id)) : null);
		storage.SetValue("$rareTrade1", array[0].Id);
		storage.SetValue("$rareTrade2", array[1].Id);
		storage.SetValue("$rareTrade3", array[2].Id);
		if (rareCard != null)
		{
			storage.SetValue("$canExchange1", boolValue: true);
			storage.SetValue("$rareCard1", rareCard.Id);
			storage.SetValue("$rareCard1Name", rareCard.Name);
		}
		else
		{
			storage.SetValue("$canExchange1", boolValue: false);
		}
	}

	[RuntimeCommand("exchange", "")]
	[UsedImplicitly]
	public void Exchange()
	{
		GameRun.RemoveDeckCards(new Card[1] { rareCard }, triggerVisual: true);
	}

	[RuntimeCommand("trade", "")]
	[UsedImplicitly]
	public IEnumerator Trade(int index)
	{
		LoseExhibit("WaijieYouxiji");
		yield return GameRun.GainExhibitRunner(LBoL.Core.Library.CreateExhibit<WaijieYanshuang>(), triggerVisual: true, new VisualSourceData
		{
			SourceType = VisualSourceType.Vn,
			Index = index
		});
	}
}
