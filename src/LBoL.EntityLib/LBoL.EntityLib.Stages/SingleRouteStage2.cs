using System;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.EntityLib.Adventures.FirstPlace;

namespace LBoL.EntityLib.Stages;

[UsedImplicitly]
public sealed class SingleRouteStage2 : Stage
{
	public SingleRouteStage2()
	{
		Level = 3;
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true) { "11" };
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true) { "14" };
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true) { "17" };
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true) { "Aya" };
		BossPool = new RepeatableRandomPool<string> { "Junko" };
		FirstAdventurePool = new UniqueRandomPool<Type>
		{
			typeof(MiyoiBartender),
			typeof(WatatsukiPurify),
			typeof(DoremyPortal)
		};
	}

	public override void InitBoss(RandomGen rng)
	{
		Boss = Library.GetEnemyGroupEntry(BossPool.SampleOrDefault(rng));
	}

	public override GameMap CreateMap()
	{
		return GameMap.CreateSingleRoute(Boss.Id, StationType.Enemy, StationType.Boss);
	}
}
