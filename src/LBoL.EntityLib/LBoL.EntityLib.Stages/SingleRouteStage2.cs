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
		Level = 2;
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true) { "21" };
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true) { "24" };
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true) { "27" };
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true) { "Youmu" };
		BossPool = new RepeatableRandomPool<string> { "Tianzi" };
		FirstAdventurePool = new UniqueRandomPool<Type>
		{
			typeof(PatchouliPhilosophy),
			typeof(JunkoColorless),
			typeof(ShinmyoumaruForge)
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
