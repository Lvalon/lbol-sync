using System;
using JetBrains.Annotations;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Adventures;
using LBoL.EntityLib.Adventures.Common;
using LBoL.EntityLib.Adventures.FirstPlace;
using LBoL.EntityLib.Adventures.Shared23;
using LBoL.EntityLib.Adventures.Stage3;

namespace LBoL.EntityLib.Stages.NormalStages;

[UsedImplicitly]
public sealed class WindGodLake : NormalStageBase
{
	private const float W = 1.2f;

	public WindGodLake()
	{
		Level = 3;
		CardUpgradedChance = 0.5f;
		TradeAdventureType = typeof(SumirekoGathering);
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true)
		{
			"31",
			"32",
			"33"
		};
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true)
		{
			"34",
			"35",
			"36"
		};
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true)
		{
			"37",
			"38",
			"39"
		};
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true)
		{
			"Clownpiece",
			"Siji",
			"Doremy"
		};
		BossPool = new RepeatableRandomPool<string>
		{
			"Sanae",
			"Remilia",
			"Junko"
		};
		StoryFirstEliteId = "Doremy";
		StoryBossId = "Sanae";
		FirstAdventurePool = new UniqueRandomPool<Type>
		{
			typeof(MiyoiBartender),
			typeof(WatatsukiPurify),
			typeof(DoremyPortal)
		};
		AdventurePool = new UniqueRandomPool<Type>(fallback: true)
		{
			typeof(YorigamiSisters),
			typeof(PrismriverChaos),
			typeof(HatateInterview),
			typeof(HinaCollect),
			typeof(KogasaSpook),
			typeof(KosuzuBookstore),
			typeof(NarekoPuzzle),
			typeof(NueUfo),
			{
				typeof(MedicinePoison),
				1.2f
			},
			{
				typeof(BackgroundDancers),
				1.2f
			},
			{
				typeof(MikoDonation),
				1.2f
			},
			{
				typeof(SatoriCounseling),
				1.2f
			},
			{
				typeof(NarumiOfferCard),
				1.2f
			}
		};
		TradeAdventureType = typeof(SumirekoGathering);
	}
}
