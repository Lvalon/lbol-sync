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
		IsNormalStage = true;
		Level = 4;
		EternalStageMusic = true;
		DontAutoOpenMapInEntry = true;
		EnterWithSpecialPresentation = true;
		BossPool = new RepeatableRandomPool<string> { "Seija" };
		SentinelExhibitType = typeof(KongZhanpinhe);
	}

	public override void InitBoss(RandomGen rng)
	{
		Boss = Library.GetEnemyGroupEntry(BossPool.SampleOrDefault(rng));
	}

	public override GameMap CreateMap()
	{
		return GameMap.CreateSingleRoute(Boss.Id, StationType.Shop, StationType.Gap, StationType.Boss);
	}
}
