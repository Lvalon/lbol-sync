using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using Yarn;

namespace LBoL.EntityLib.Adventures.Shared23;

[AdventureInfo(WeighterType = typeof(NarekoPuzzleWeighter))]
public sealed class NarekoPuzzle : Adventure
{
	private class NarekoPuzzleWeighter : IAdventureWeighter
	{
		public float WeightFor(Type type, GameRunController gameRun)
		{
			float num = 0f;
			int num2 = 0;
			if (gameRun.BaseDeckPositiveNonbasic.Any((Card c) => c.Config.Rarity == Rarity.Common))
			{
				num += 0.2f;
				num2++;
			}
			if (gameRun.BaseDeckPositiveNonbasic.Any((Card c) => c.Config.Rarity == Rarity.Uncommon))
			{
				num += 0.3f;
				num2++;
			}
			if (gameRun.BaseDeckPositiveNonbasic.Any((Card c) => c.Config.Rarity == Rarity.Rare))
			{
				num += 0.5f;
				num2++;
			}
			if (num2 < 2)
			{
				return 0f;
			}
			return num;
		}
	}

	private Card _cardA;

	private Card _cardB;

	private Card _cardC;

	protected override void InitVariables(IVariableStorage storage)
	{
		List<Card> list = GameRun.BaseDeckPositiveNonbasic.Where((Card c) => c.Config.Rarity == Rarity.Common).ToList();
		List<Card> list2 = GameRun.BaseDeckPositiveNonbasic.Where((Card c) => c.Config.Rarity == Rarity.Uncommon).ToList();
		List<Card> list3 = GameRun.BaseDeckPositiveNonbasic.Where((Card c) => c.Config.Rarity == Rarity.Rare).ToList();
		storage.SetValue("$hasCardA", list.Count > 0);
		storage.SetValue("$hasCardB", list2.Count > 0);
		storage.SetValue("$hasCardC", list3.Count > 0);
		if (list.Count > 0)
		{
			_cardA = list.Sample(GameRun.GameRunEventRng);
			storage.SetValue("$cardA", _cardA.Id);
			storage.SetValue("$isUpgradedA", _cardA.IsUpgraded);
		}
		if (list2.Count > 0)
		{
			_cardB = list2.Sample(GameRun.GameRunEventRng);
			storage.SetValue("$cardB", _cardB.Id);
			storage.SetValue("$isUpgradedB", _cardB.IsUpgraded);
			Exhibit exhibit = Stage.RollExhibitInAdventure(new ExhibitWeightTable(RarityWeightTable.OnlyCommon, new AppearanceWeightTable(1f, 0f, 1f, 0f)));
			storage.SetValue("$exhibitB", exhibit.Id);
			storage.SetValue("$hasExhibitB", !exhibit.Config.IsSentinel);
		}
		if (list3.Count > 0)
		{
			_cardC = list3.Sample(GameRun.GameRunEventRng);
			storage.SetValue("$cardC", _cardC.Id);
			storage.SetValue("$isUpgradedC", _cardC.IsUpgraded);
			Exhibit exhibit2 = Stage.RollExhibitInAdventure(new ExhibitWeightTable(RarityWeightTable.OnlyUncommon, new AppearanceWeightTable(1f, 0f, 1f, 0f)));
			storage.SetValue("$exhibitC", exhibit2.Id);
			storage.SetValue("$hasExhibitC", !exhibit2.Config.IsSentinel);
		}
	}

	[RuntimeCommand("tradeCard", "")]
	[UsedImplicitly]
	public void TradeCard(int index)
	{
		Card card = null;
		switch (index)
		{
		case 1:
			card = _cardA;
			break;
		case 2:
			card = _cardB;
			break;
		case 3:
			card = _cardC;
			break;
		}
		if (card != null && GameRun.BaseDeckPositiveNonbasic.Contains(card))
		{
			GameRun.RemoveDeckCard(card);
		}
	}
}
