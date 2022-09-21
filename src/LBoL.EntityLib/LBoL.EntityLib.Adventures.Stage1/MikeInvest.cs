using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Other.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.Stage1;

[AdventureInfo(WeighterType = typeof(MikeInvestWeighter))]
[UsedImplicitly]
public sealed class MikeInvest : Adventure
{
	private class MikeInvestWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			int money = gameRun.Money;
			if (money < 40 || money < 100)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private const int LongMoney = 40;

	private const int ShortMoney = 100;

	protected override void InitVariables(IVariableStorage storage)
	{
		GainTreasure gainTreasure = LBoL.Core.Library.CreateCard<GainTreasure>();
		storage.SetValue("$gainTreasure", gainTreasure.Id);
		storage.SetValue("$gainTreasureName", gainTreasure.Name);
		Card[] array = GameRun.RollCards(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.NormalLoot), 1);
		string id = array[0].Id;
		string name = array[0].Name;
		storage.SetValue("$longMoney", 40f);
		storage.SetValue("$shortMoney", 100f);
		storage.SetValue("$cardReward", id);
		storage.SetValue("$cardRareName", name);
	}
}
