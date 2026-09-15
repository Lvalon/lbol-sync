using System;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Randoms;
using LBoL.Core.SaveData;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using LBoL.EntityLib.Adventures.Common;
using LBoL.EntityLib.Adventures.Shared12;
using LBoL.EntityLib.Adventures.Stage1;

namespace LBoL.EntityLib.Stages.NormalStages;

[UsedImplicitly]
public sealed class BambooForest : NormalStageBase
{
	private const float W = 1.2f;

	private const string ForceSanyueFlag = "ForceSanyue";

	private const string Force11Flag = "Force11";

	private const string Force14Flag = "Force14";

	private const string Force17Flag = "Force17";

	public BambooForest()
	{
		Level = 1;
		CardUpgradedChance = 0f;
		IsSelectingBoss = true;
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true)
		{
			"11",
			"12",
			"13"
		};
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true)
		{
			"14",
			"15",
			"16"
		};
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true)
		{
			"17",
			"18",
			"19"
		};
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true)
		{
			"Sanyue",
			"Aya",
			"Rin"
		};
		StoryFirstEliteId = "Sanyue";
		AdventurePool = new UniqueRandomPool<Type>(fallback: true)
		{
			typeof(YorigamiSisters),
			typeof(PrismriverChaos),
			typeof(HecatiaTshirt),
			typeof(KeineSales),
			typeof(MikeInvest),
			typeof(YoumuDelivery),
			{
				typeof(AssistKagerou),
				1.2f
			},
			{
				typeof(EternityAscension),
				1.2f
			},
			{
				typeof(KaguyaVersusMokou),
				1.2f
			},
			{
				typeof(MystiaBbq),
				1.2f
			},
			{
				typeof(ParseeJealousy),
				1.2f
			},
			{
				typeof(RumiaDriving),
				1.2f
			},
			{
				typeof(TewiThreat),
				1.2f
			}
		};
	}

	public override void InitExtraFlags(ProfileSaveData userProfile)
	{
		if (!userProfile.EnemyGroupRevealed.Contains("Sanyue"))
		{
			ExtraFlags.Add("ForceSanyue");
		}
		if (!userProfile.EnemyGroupRevealed.Contains("11"))
		{
			ExtraFlags.Add("Force11");
		}
		if (!userProfile.EnemyGroupRevealed.Contains("14"))
		{
			ExtraFlags.Add("Force14");
		}
		if (!userProfile.EnemyGroupRevealed.Contains("17"))
		{
			ExtraFlags.Add("Force17");
		}
	}

	public override EnemyGroupEntry GetEnemies(Station station)
	{
		switch (station.Act)
		{
		case 1:
			if (ExtraFlags.Contains("Force11"))
			{
				ExtraFlags.Remove("Force11");
				EnemyPoolAct1.Remove("11", removeFallback: false);
				return Library.GetEnemyGroupEntry("11");
			}
			break;
		case 2:
			if (ExtraFlags.Contains("Force14"))
			{
				ExtraFlags.Remove("Force14");
				EnemyPoolAct2.Remove("14", removeFallback: false);
				return Library.GetEnemyGroupEntry("14");
			}
			break;
		case 3:
			if (ExtraFlags.Contains("Force17"))
			{
				ExtraFlags.Remove("Force17");
				EnemyPoolAct3.Remove("17", removeFallback: false);
				return Library.GetEnemyGroupEntry("17");
			}
			break;
		}
		return base.GetEnemies(station);
	}

	public override EnemyGroupEntry GetEliteEnemies(Station station)
	{
		if (!ExtraFlags.Contains("ForceSanyue"))
		{
			if (GameRun.Mode != GameMode.StoryMode && station.Act == 1)
			{
				string text = EliteEnemyPool.Without("Aya").Sample(GameRun.StationRng);
				EliteEnemyPool.Remove(text, removeFallback: false);
				return Library.GetEnemyGroupEntry(text);
			}
			return base.GetEliteEnemies(station);
		}
		ExtraFlags.Remove("ForceSanyue");
		EliteEnemyPool.Remove("Sanyue", removeFallback: false);
		return Library.GetEnemyGroupEntry("Sanyue");
	}
}
