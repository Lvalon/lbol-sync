using System;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Other.Misfortune;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(ParseeJealousyWeighter))]
public sealed class ParseeJealousy : Adventure
{
	private class ParseeJealousyWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			return (gameRun.Player.Exhibits.Count((Exhibit e) => e.LosableType == ExhibitLosableType.Losable) > 0) ? 1 : 0;
		}
	}

	protected override void InitVariables(IVariableStorage storage)
	{
		Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(new RarityWeightTable(0.5f, 0.33f, 0.17f, 0f), new AppearanceWeightTable(1f, 0f, 1f, 0f)), (ExhibitConfig config) => config.LosableType == ExhibitLosableType.Losable);
		storage.SetValue("$exhibitPassBy", exhibit.Id);
		Jealousy jealousy = LBoL.Core.Library.CreateCard<Jealousy>();
		storage.SetValue("$jealousy", jealousy.Id);
		storage.SetValue("$jealousyName", jealousy.Name);
	}

	[RuntimeCommand("getExhibit", "")]
	[UsedImplicitly]
	public void GetExhibit()
	{
		Exhibit[] array = GameRun.Player.Exhibits.Where((Exhibit e) => e.LosableType == ExhibitLosableType.Losable).SampleManyOrAll(2, GameRun.AdventureRng);
		if (array[0] != null)
		{
			Storage.SetValue("$canExchangeExhibit", boolValue: true);
			Storage.SetValue("$exhibit", array[0].Id);
			Storage.SetValue("$exhibitName", array[0].Name);
		}
		if (array[1] != null)
		{
			Storage.SetValue("$canExchangeExhibit2", boolValue: true);
			Storage.SetValue("$exhibit2", array[1].Id);
			Storage.SetValue("$exhibit2Name", array[1].Name);
		}
	}
}
