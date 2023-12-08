using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using YamlDotNet.Serialization;

namespace LBoL.Core.Stats;

[Serializable]
public sealed class GameRunStats
{
	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<string> ExhibitsRevealed = new List<string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<string> CardsRevealed = new List<string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<string> Bosses = new List<string>();

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitEmptyCollections)]
	public List<StageStats> Stages = new List<StageStats>();

	public bool PlayerSuicide;

	public int ContinuousTurnCount;

	public int PerfectElite;

	public int PerfectBoss;

	public int MaxSingleAttackDamage;

	public int ShopConsumed;

	public int MaxHpGained;

	public int TotalGainTreasure;

	[YamlMember(DefaultValuesHandling = DefaultValuesHandling.OmitDefaults)]
	[DefaultValue(true)]
	public bool NoExhibitFlag = true;

	public GameRunStats Clone()
	{
		return new GameRunStats
		{
			ExhibitsRevealed = ExhibitsRevealed.ToList(),
			CardsRevealed = ExhibitsRevealed.ToList(),
			Bosses = Bosses.ToList(),
			Stages = Stages.ToList(),
			PlayerSuicide = PlayerSuicide,
			ContinuousTurnCount = ContinuousTurnCount,
			PerfectElite = PerfectElite,
			PerfectBoss = PerfectBoss,
			MaxSingleAttackDamage = MaxSingleAttackDamage,
			ShopConsumed = ShopConsumed,
			MaxHpGained = MaxHpGained,
			TotalGainTreasure = TotalGainTreasure,
			NoExhibitFlag = NoExhibitFlag
		};
	}
}
