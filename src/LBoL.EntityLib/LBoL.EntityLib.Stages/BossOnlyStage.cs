using System;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Stations;
using LBoL.EntityLib.Exhibits;

namespace LBoL.EntityLib.Stages;

public sealed class BossOnlyStage : Stage
{
	private string[] BossIds;

	public BossOnlyStage()
	{
		SentinelExhibitType = typeof(KongZhanpinhe);
	}

	public BossOnlyStage WithLevel(int level)
	{
		Level = level;
		return this;
	}

	public override void InitBoss(RandomGen rng)
	{
		Boss = Library.GetEnemyGroupEntry(Level switch
		{
			1 => "Koishi", 
			2 => "Tianzi", 
			3 => "Junko", 
			4 => "Sanae", 
			_ => throw new ArgumentOutOfRangeException(), 
		});
	}

	public override GameMap CreateMap()
	{
		return GameMap.CreateSingleRoute(Boss.Id, StationType.Boss);
	}
}
