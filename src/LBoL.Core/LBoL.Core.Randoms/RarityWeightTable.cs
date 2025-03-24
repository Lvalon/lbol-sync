using System;
using LBoL.Base;

namespace LBoL.Core.Randoms;

public sealed class RarityWeightTable
{
	public static readonly RarityWeightTable AllOnes = new RarityWeightTable(1f, 1f, 1f, 1f);

	public static readonly RarityWeightTable BattleCard = new RarityWeightTable(1f, 1f, 0.5f, 0f);

	public static readonly RarityWeightTable NonCommon = new RarityWeightTable(0f, 1f, 0.5f, 0f);

	public static readonly RarityWeightTable NoneRare = new RarityWeightTable(1f, 1f, 0f, 0f);

	public static readonly RarityWeightTable EnemyCard = new RarityWeightTable(1f, 0.5f, 0.05f, 0f);

	public static readonly RarityWeightTable EliteCard = new RarityWeightTable(1f, 0.8f, 0.15f, 0f);

	public static readonly RarityWeightTable ShopCard = new RarityWeightTable(1f, 0.7f, 0.15f, 0f);

	public static readonly RarityWeightTable OnlyCommon = new RarityWeightTable(1f, 0f, 0f, 0f);

	public static readonly RarityWeightTable OnlyUncommon = new RarityWeightTable(0f, 1f, 0f, 0f);

	public static readonly RarityWeightTable OnlyRare = new RarityWeightTable(0f, 0f, 1f, 0f);

	public float Common { get; }

	public float Uncommon { get; }

	public float Rare { get; }

	public float Mythic { get; }

	public RarityWeightTable(float common, float uncommon, float rare, float mythic)
	{
		Common = common;
		Uncommon = uncommon;
		Rare = rare;
		Mythic = mythic;
	}

	public float WeightFor(Rarity rarity)
	{
		return rarity switch
		{
			Rarity.Common => Common, 
			Rarity.Uncommon => Uncommon, 
			Rarity.Rare => Rare, 
			Rarity.Mythic => Mythic, 
			_ => throw new ArgumentOutOfRangeException("rarity", rarity, null), 
		};
	}

	public override string ToString()
	{
		return $"RarityWeightTable common=[{Common}], uncommon=[{Uncommon}], rare=[{Rare}], mythic=[{Mythic}]";
	}
}
