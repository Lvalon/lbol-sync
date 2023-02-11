using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Cards.Other.Adventure;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared12;

[AdventureInfo(WeighterType = typeof(MikeInvestWeighter))]
[UsedImplicitly]
public sealed class MikeInvest : Adventure
{
	private class MikeInvestWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			if (gameRun.Money < 100)
			{
				return 0f;
			}
			return 1f;
		}
	}

	private const int LongMoneyMin = 30;

	private const int LongMoneyMax = 40;

	private const int ShortMoney = 100;

	protected override void InitVariables(IVariableStorage storage)
	{
		GainTreasure gainTreasure = LBoL.Core.Library.CreateCard<GainTreasure>();
		storage.SetValue("$gainTreasure", gainTreasure.Id);
		Card card = GameRun.RollCard(GameRun.AdventureRng, new CardWeightTable(RarityWeightTable.OnlyRare, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot));
		storage.SetValue("$longMoney", GameRun.AdventureRng.NextInt(30, 40));
		storage.SetValue("$shortMoney", 100f);
		storage.SetValue("$cardReward", card.Id);
	}
}
