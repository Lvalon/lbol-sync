using System;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.EntityLib.Adventures.Stage2;

namespace LBoL.EntityLib.Stages;

[UsedImplicitly]
public sealed class SingleRoute : Stage
{
	public SingleRoute()
	{
		Level = 1;
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true) { "11" };
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true) { "14" };
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true) { "17" };
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true) { "Doremy" };
		BossPool = new RepeatableRandomPool<string> { "Alice" };
		AdventurePool = new UniqueRandomPool<Type>(fallback: true) { typeof(YachieOppression) };
	}

	public override void InitBoss(RandomGen rng)
	{
		Boss = Library.GetEnemyGroupEntry(BossPool.SampleOrDefault(rng));
	}

	public override GameMap CreateMap()
	{
		return GameMap.CreateSingleRoute(Boss.Id, StationType.Adventure, StationType.Boss);
	}
}
