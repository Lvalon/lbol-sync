using System;
using LBoL.Base;

namespace LBoL.Core.Randoms;

public sealed class RarityWeightTable
{
	public static readonly RarityWeightTable AllOnes = new RarityWeightTable(1f, 1f, 1f, 1f);

	public static readonly RarityWeightTable BattleCard = new RarityWeightTable(1f, 1f, 0.5f, 0f);

	public static readonly RarityWeightTable EnemyCard = new RarityWeightTable(1f, 0.6f, 0.05f, 0f);

	public static readonly RarityWeightTable EliteCard = new RarityWeightTable(1f, 0.8f, 0.2f, 0f);

	public static readonly RarityWeightTable ShopCard = new RarityWeightTable(1f, 0.7f, 0.15f, 0f);

	public static readonly RarityWeightTable ShopTool = new RarityWeightTable(1f, 0.4f, 0.15f, 0f);

	public static readonly RarityWeightTable OnlyCommon = new RarityWeightTable(1f, 0f, 0f, 0f);

	public static readonly RarityWeightTable OnlyUncommon = new RarityWeightTable(0f, 1f, 0f, 0f);

	public static readonly RarityWeightTable OnlyRare = new RarityWeightTable(0f, 0f, 1f, 0f);

	public static readonly RarityWeightTable OnlyLegendary = new RarityWeightTable(0f, 0f, 0f, 1f);

	public float Common { get; }

	public float Uncommon { get; }

	public float Rare { get; }

	public float Legendary { get; }

	public RarityWeightTable(float common, float uncommon, float rare, float legendary)
	{
		Common = common;
		Uncommon = uncommon;
		Rare = rare;
		Legendary = legendary;
	}

	public float WeightFor(Rarity rarity)
	{
		return rarity switch
		{
			Rarity.Common => Common, 
			Rarity.Uncommon => Uncommon, 
			Rarity.Rare => Rare, 
			Rarity.Mythic => Legendary, 
			_ => throw new ArgumentOutOfRangeException("rarity", rarity, null), 
		};
	}

	public static RarityWeightTable Only(Rarity rarity)
	{
		return rarity switch
		{
			Rarity.Common => OnlyCommon, 
			Rarity.Uncommon => OnlyUncommon, 
			Rarity.Rare => OnlyRare, 
			Rarity.Mythic => OnlyLegendary, 
			_ => throw new ArgumentOutOfRangeException("rarity", rarity, null), 
		};
	}
}
