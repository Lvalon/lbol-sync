using System;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.Stations;
using LBoL.EntityLib.Adventures;
using LBoL.EntityLib.Adventures.FirstPlace;
using LBoL.EntityLib.Cards.Neutral.Black;
using LBoL.EntityLib.Exhibits;
using LBoL.EntityLib.Exhibits.Common;

namespace LBoL.EntityLib.Stages;

[UsedImplicitly]
public sealed class AllStations : Stage
{
	private bool EnsureExhibit { get; set; } = true;

	public AllStations()
	{
		Level = 2;
		CardUpgradedChance = 0.5f;
		EnemyPoolAct1 = new UniqueRandomPool<string>(fallback: true) { "11" };
		EnemyPoolAct2 = new UniqueRandomPool<string>(fallback: true) { "14" };
		EnemyPoolAct3 = new UniqueRandomPool<string>(fallback: true) { "17" };
		EliteEnemyPool = new UniqueRandomPool<string>(fallback: true)
		{
			"Nitori",
			"Youmu",
			"Kokoro"
		};
		BossPool = new RepeatableRandomPool<string> { "Sakuya" };
		AdventurePool = new UniqueRandomPool<Type>(fallback: true) { typeof(DoremyPortal) };
		SupplyAdventureType = typeof(Supply);
		TradeAdventureType = typeof(SumirekoGathering);
		SentinelExhibitType = typeof(KongZhanpinhe);
	}

	public override Card[] GetShopNormalCards()
	{
		Card[] shopNormalCards = base.GetShopNormalCards();
		shopNormalCards[0] = Library.CreateCard<HinaAttack>();
		return shopNormalCards;
	}

	public override Exhibit GetShopExhibit(bool shopOnly)
	{
		if (!GameRun.Player.HasExhibit<SunhuaiHufu>() && EnsureExhibit)
		{
			EnsureExhibit = false;
			return Library.CreateExhibit<SunhuaiHufu>();
		}
		return base.GetShopExhibit(shopOnly);
	}

	public override Exhibit GetEliteEnemyExhibit()
	{
		if (!GameRun.Player.HasExhibit<SunhuaiHufu>() && EnsureExhibit)
		{
			EnsureExhibit = false;
			return Library.CreateExhibit<SunhuaiHufu>();
		}
		return base.GetEliteEnemyExhibit();
	}

	public override void InitBoss(RandomGen rng)
	{
		Boss = Library.GetEnemyGroupEntry(BossPool.SampleOrDefault(rng));
	}

	public override GameMap CreateMap()
	{
		return GameMap.CreateFourRoute(Boss.Id, StationType.Shop, StationType.EliteEnemy, StationType.Gap, StationType.Adventure, StationType.Shop, StationType.Supply, StationType.Gap, StationType.Enemy, StationType.Shop, StationType.EliteEnemy, StationType.Adventure, StationType.Supply, StationType.Shop, StationType.Enemy, StationType.Enemy, StationType.Enemy);
	}
}
