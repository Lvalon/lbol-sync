using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.EntityLib.Exhibits;

namespace LBoL.EntityLib.Stages;

[UsedImplicitly]
public sealed class BattleAdvTest : Stage
{
	public BattleAdvTest()
	{
		Level = 2;
		BossPool = new RepeatableRandomPool<string> { "Remilia" };
		SentinelExhibitType = typeof(KongZhanpinhe);
	}

	public override void InitBoss(RandomGen rng)
	{
		Boss = Library.GetEnemyGroupEntry(BossPool.SampleOrDefault(rng));
	}

	public override GameMap CreateMap()
	{
		return GameMap.CreateSingleRoute(Boss.Id, StationType.BattleAdvTest, StationType.BattleAdvTest, StationType.BattleAdvTest, StationType.BattleAdvTest, StationType.BattleAdvTest, StationType.Boss);
	}
}
