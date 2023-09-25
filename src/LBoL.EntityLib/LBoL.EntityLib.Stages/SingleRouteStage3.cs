using System;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.EntityLib.Adventures.FirstPlace;

namespace LBoL.EntityLib.Stages;

[UsedImplicitly]
public sealed class SingleRouteStage3 : Stage
{
	public SingleRouteStage3()
	{
		Level = 3;
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true) { "31" };
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true) { "34" };
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true) { "37" };
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true) { "Clownpiece" };
		BossPool = new RepeatableRandomPool<string> { "Seija" };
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
		return GameMap.CreateSingleRoute(Boss.Id, StationType.Enemy, StationType.Shop, StationType.Boss);
	}
}
