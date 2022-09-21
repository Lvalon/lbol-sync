using System;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Adventures;
using LBoL.EntityLib.Adventures.Common;
using LBoL.EntityLib.Adventures.Shared23;
using LBoL.EntityLib.Adventures.Stage2;
using LBoL.EntityLib.Adventures.Stage3;

namespace LBoL.EntityLib.Stages.NormalStages;

[UsedImplicitly]
public sealed class WindGodLake : NormalStageBase
{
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
		AdventurePool = new UniqueRandomPool<Type>(fallback: true)
		{
			typeof(NarumiOfferCard),
			typeof(HatateInterview),
			typeof(MedicinePoison),
			typeof(NazrinDetect),
			typeof(BackgroundDancers),
			typeof(DoremyPortal),
			typeof(HinaCollect),
			typeof(SatoriCounseling)
		};
		TradeAdventureType = typeof(SumirekoGathering);
	}

	public override Type GetAdventure()
	{
		if (AdventureHistory.Count == 0)
		{
			return new Type[2]
			{
				typeof(MiyoiBartender),
				typeof(WatatsukiPurify)
			}.Sample(GameRun.StationRng);
		}
		return base.GetAdventure();
	}
}
