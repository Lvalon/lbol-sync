using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

public sealed class ParseeJealousy : Adventure
{
	private Card card;

	protected override void InitVariables(IVariableStorage storage)
	{
		Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(new RarityWeightTable(0.5f, 0.33f, 0.17f, 0f), new AppearanceWeightTable(1f, 0f, 1f, 0f)), (ExhibitConfig config) => config.LosableType == ExhibitLosableType.Losable);
		storage.SetValue("$exhibitPassBy", exhibit.Id);
		storage.SetValue("$exhibitPassByName", exhibit.Name);
		card = GameRun.BaseDeck.Where((Card e) => e.Config.Rarity == Rarity.Rare).SampleOrDefault(GameRun.AdventureRng);
		if (card != null)
		{
			storage.SetValue("$canExchangeCard", boolValue: true);
			storage.SetValue("$card", card.Id);
			storage.SetValue("$cardName", card.Name);
		}
		Jealousy jealousy = LBoL.Core.Library.CreateCard<Jealousy>();
		storage.SetValue("$jealousy", jealousy.Id);
		storage.SetValue("$jealousyName", jealousy.Name);
	}

	[RuntimeCommand("dropCard", "")]
	[UsedImplicitly]
	public void DropCard()
	{
		GameRun.RemoveDeckCards(new Card[1] { card }, triggerVisual: true);
	}

	[RuntimeCommand("getExhibit", "")]
	[UsedImplicitly]
	public void GetExhibit()
	{
		Exhibit exhibit = GameRun.Player.Exhibits.Where((Exhibit e) => e.LosableType == ExhibitLosableType.Losable).SampleOrDefault(GameRun.AdventureRng);
		if (exhibit != null)
		{
			Storage.SetValue("$canExchangeExhibit", boolValue: true);
			Storage.SetValue("$exhibit", exhibit.Id);
			Storage.SetValue("$exhibitName", exhibit.Name);
		}
	}
}
