using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.EntityLib.Exhibits;

namespace LBoL.EntityLib.Stages.NormalStages;

[UsedImplicitly]
public sealed class FinalStage : Stage
{
	public FinalStage()
	{
		Level = 4;
		BossPool = new RepeatableRandomPool<string> { "Seija" };
		SentinelExhibitType = typeof(KongZhanpinhe);
	}

	public override GameMap CreateMapAndBoss()
	{
		RandomGen rng = new RandomGen(MapSeed);
		Boss = Library.GetEnemyGroupEntry(BossPool.SampleOrDefault(rng));
		return GameMap.CreateSingleRoute(Boss.Id, StationType.Shop, StationType.Gap, StationType.Boss);
	}
}
