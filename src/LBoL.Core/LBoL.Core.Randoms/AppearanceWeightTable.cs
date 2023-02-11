using System;
using LBoL.Base;

namespace LBoL.Core.Randoms;

public sealed class AppearanceWeightTable
{
	public static readonly AppearanceWeightTable AllOnes = new AppearanceWeightTable(1f, 1f, 1f, 1f);

	public static readonly AppearanceWeightTable OnlyShopOnly = new AppearanceWeightTable(0f, 1f, 0f, 0f);

	public static readonly AppearanceWeightTable OnlyNonShop = new AppearanceWeightTable(0f, 0f, 1f, 0f);

	public static readonly AppearanceWeightTable NotInShop = new AppearanceWeightTable(1f, 0f, 1f, 0f);

	public float Anywhere { get; }

	public float ShopOnly { get; }

	public float NonShop { get; }

	public float Nowhere { get; }

	public AppearanceWeightTable(float anywhere, float shopOnly, float nonShop, float nowhere)
	{
		Anywhere = anywhere;
		ShopOnly = shopOnly;
		NonShop = nonShop;
		Nowhere = nowhere;
	}

	public float WeightFor(AppearanceType appearance)
	{
		return appearance switch
		{
			AppearanceType.Anywhere => Anywhere, 
			AppearanceType.ShopOnly => ShopOnly, 
			AppearanceType.NonShop => NonShop, 
			AppearanceType.Nowhere => Nowhere, 
			_ => throw new ArgumentOutOfRangeException("appearance", appearance, null), 
		};
	}
}
