using System;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Adventures.Common;
using LBoL.EntityLib.Adventures.Series;
using LBoL.EntityLib.Adventures.Shared23;
using LBoL.EntityLib.Adventures.Stage1;
using LBoL.EntityLib.Adventures.Stage2;

namespace LBoL.EntityLib.Stages.NormalStages;

[UsedImplicitly]
public sealed class XuanwuRavine : NormalStageBase
{
	public XuanwuRavine()
	{
		Level = 2;
		CardUpgradedChance = 0.25f;
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true)
		{
			"21",
			"22",
			"23"
		};
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true)
		{
			"24",
			"25",
			"26"
		};
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true)
		{
			"27",
			"28",
			"29"
		};
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true)
		{
			"Nitori",
			"Youmu",
			"Kokoro"
		};
		BossPool = new RepeatableRandomPool<string>
		{
			"Long",
			"Tianzi",
			"Yuyuko"
		};
		AdventurePool = new UniqueRandomPool<Type>(fallback: true)
		{
			typeof(NarumiOfferCard),
			typeof(YorigamiSisters),
			typeof(KeineSales),
			typeof(BackgroundDancers),
			typeof(HatateInterview),
			typeof(NazrinDetect),
			typeof(YoumuDelivery),
			typeof(MedicinePoison),
			typeof(HinaCollect),
			typeof(SatoriCounseling),
			typeof(RingoEmp),
			typeof(YachieOppression),
			typeof(ShinmyoumaruForge)
		};
	}

	public override Type GetAdventure()
	{
		if (AdventureHistory.Count == 0)
		{
			return new Type[3]
			{
				typeof(RemiliaMeet),
				typeof(JunkoColorless),
				typeof(PatchouliPhilosophy)
			}.Sample(GameRun.StationRng);
		}
		return base.GetAdventure();
	}
}
