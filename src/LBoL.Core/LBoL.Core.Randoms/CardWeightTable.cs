using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using LBoL.Base;
using LBoL.ConfigData;

namespace LBoL.Core.Randoms;

public sealed class CardWeightTable
{
	public static readonly CardWeightTable AllOnes = new CardWeightTable(RarityWeightTable.AllOnes, OwnerWeightTable.Valid, CardTypeWeightTable.AllOnes);

	public static readonly CardWeightTable WithoutTool = new CardWeightTable(RarityWeightTable.AllOnes, OwnerWeightTable.Valid, CardTypeWeightTable.CanBeLoot);

	public static readonly CardWeightTable OnlyTool = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Valid, CardTypeWeightTable.OnlyTool);

	public static readonly CardWeightTable ShopAtk = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlyAttack, includeOutsideKeyword: true);

	public static readonly CardWeightTable ShopDef = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlyDefense, includeOutsideKeyword: true);

	public static readonly CardWeightTable ShopSkl = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlySkill, includeOutsideKeyword: true);

	public static readonly CardWeightTable ShopAbl = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.OnlyAbility, includeOutsideKeyword: true);

	public static readonly CardWeightTable ShopSkillAndFriend = new CardWeightTable(RarityWeightTable.ShopCard, OwnerWeightTable.Hierarchy, CardTypeWeightTable.ShopSkillAndFriend, includeOutsideKeyword: true);

	private const float GadgetsRatio = 2f;

	public RarityWeightTable RarityTable { get; }

	public OwnerWeightTable OwnerTable { get; }

	public CardTypeWeightTable CardTypeTable { get; }

	public bool IncludeOutsideKeyword { get; }

	public CardWeightTable(RarityWeightTable rarityTable, OwnerWeightTable ownerTable, CardTypeWeightTable cardTypeTable, bool includeOutsideKeyword = false)
	{
		RarityTable = rarityTable;
		OwnerTable = ownerTable;
		CardTypeTable = cardTypeTable;
		IncludeOutsideKeyword = includeOutsideKeyword;
	}

	public CardWeightTable(RarityWeightTable rarityTable)
		: this(rarityTable, OwnerWeightTable.Valid, CardTypeWeightTable.AllOnes)
	{
	}

	public static implicit operator CardWeightTable(RarityWeightTable rarityTable)
	{
		return new CardWeightTable(rarityTable);
	}

	public CardWeightTable(OwnerWeightTable ownerTable)
		: this(RarityWeightTable.AllOnes, ownerTable, CardTypeWeightTable.AllOnes)
	{
	}

	public static implicit operator CardWeightTable(OwnerWeightTable ownerTable)
	{
		return new CardWeightTable(ownerTable);
	}

	public CardWeightTable(CardTypeWeightTable cardTypeTable)
		: this(RarityWeightTable.AllOnes, OwnerWeightTable.Valid, cardTypeTable)
	{
	}

	public static implicit operator CardWeightTable(CardTypeWeightTable cardTypeTable)
	{
		return new CardWeightTable(cardTypeTable);
	}

	public float WeightFor(CardConfig cardConfig, [MaybeNull] string playerId, ISet<string> exhibitOwnerIds)
	{
		float num = RarityTable.WeightFor(cardConfig.Rarity);
		string owner = cardConfig.Owner;
		if (owner == null)
		{
			num *= OwnerTable.Neutral;
		}
		else if (playerId != null && owner == playerId)
		{
			num *= OwnerTable.Player;
		}
		else
		{
			num = ((!exhibitOwnerIds.Contains(owner)) ? (num * OwnerTable.Other) : (num * OwnerTable.ExhibitOwner));
		}
		num *= CardTypeTable.WeightFor(cardConfig.Type);
		if (cardConfig.Keywords.HasFlag(Keyword.Gadgets))
		{
			num *= (IncludeOutsideKeyword ? 2f : 0f);
		}
		return num;
	}

	public override string ToString()
	{
		return $"CardWeightTable: rarity=[{RarityTable}], owner=[{OwnerTable}], card-type=[{CardTypeTable}]";
	}
}
