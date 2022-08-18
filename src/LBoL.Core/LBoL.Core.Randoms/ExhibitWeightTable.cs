using LBoL.ConfigData;

namespace LBoL.Core.Randoms;

public sealed class ExhibitWeightTable
{
	public static readonly ExhibitWeightTable AllOnes = new ExhibitWeightTable(RarityWeightTable.AllOnes, AppearanceWeightTable.AllOnes);

	public RarityWeightTable RarityTable { get; }

	public AppearanceWeightTable AppearanceTable { get; }

	public ExhibitWeightTable(RarityWeightTable rarityTable, AppearanceWeightTable appearanceTable)
	{
		RarityTable = rarityTable;
		AppearanceTable = appearanceTable;
	}

	public ExhibitWeightTable(RarityWeightTable rarityTable)
		: this(rarityTable, AppearanceWeightTable.AllOnes)
	{
	}

	public ExhibitWeightTable(AppearanceWeightTable shopTable)
		: this(RarityWeightTable.AllOnes, shopTable)
	{
	}

	public static implicit operator ExhibitWeightTable(RarityWeightTable rarityTable)
	{
		return new ExhibitWeightTable(rarityTable);
	}

	public static implicit operator ExhibitWeightTable(AppearanceWeightTable appearanceTable)
	{
		return new ExhibitWeightTable(appearanceTable);
	}

	public float WeightFor(ExhibitConfig exhibitConfig)
	{
		return RarityTable.WeightFor(exhibitConfig.Rarity) * AppearanceTable.WeightFor(exhibitConfig.Appearance);
	}
}
