using System;
using JetBrains.Annotations;
using LBoL.Core.Randoms;
using LBoL.EntityLib.Adventures.Common;
using LBoL.EntityLib.Adventures.FirstPlace;
using LBoL.EntityLib.Adventures.Shared12;
using LBoL.EntityLib.Adventures.Shared23;
using LBoL.EntityLib.Adventures.Stage2;

namespace LBoL.EntityLib.Stages.NormalStages;

[UsedImplicitly]
public sealed class XuanwuRavine : NormalStageBase
{
	private const float W = 1.4f;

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
		StoryFirstEliteId = "Nitori";
		StoryBossId = "Long";
		FirstAdventurePool = new UniqueRandomPool<Type>
		{
			typeof(PatchouliPhilosophy),
			typeof(JunkoColorless),
			typeof(ShinmyoumaruForge)
		};
		AdventurePool = new UniqueRandomPool<Type>(fallback: true)
		{
			typeof(YorigamiSisters),
			typeof(PrismriverChaos),
			typeof(HecatiaTshirt),
			typeof(KeineSales),
			typeof(MikeInvest),
			typeof(YoumuDelivery),
			typeof(HatateInterview),
			typeof(HinaCollect),
			typeof(KogasaSpook),
			typeof(KosuzuBookstore),
			typeof(NarekoPuzzle),
			typeof(NueUfo),
			{
				typeof(BuduSuanming),
				1.4f
			},
			{
				typeof(YachieOppression),
				1.4f
			},
			{
				typeof(RemiliaMeet),
				1.4f
			},
			{
				typeof(RingoEmp),
				1.4f
			},
			{
				typeof(NazrinDetect),
				1.4f
			}
		};
	}
}
