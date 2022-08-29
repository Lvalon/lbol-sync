using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core.Adventures;
using LBoL.Core.Attributes;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.SaveData;
using LBoL.Core.Stations;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core;

[Localizable]
public abstract class Stage : GameEntity
{
	internal override GameEventPriority DefaultEventPriority => (GameEventPriority)0;

	public StageConfig Config { get; private set; }

	public int Index { get; internal set; }

	public ulong MapSeed { get; internal set; }

	public int Level { get; protected internal set; }

	public override string Name => Config.Name;

	public bool IsSelectingBoss { get; protected set; }

	public string SelectedBoss { get; private set; }

	public Type SentinelExhibitType
	{
		[return: MaybeNull]
		get;
		protected set;
	}

	public Type DebutAdventureType { get; internal set; }

	public Type SupplyAdventureType { get; protected set; }

	public Type TradeAdventureType { get; protected set; }

	public bool IsNormalFinalStage { get; internal set; }

	public bool IsTrueEndFinalStage { get; internal set; }

	public EnemyGroupEntry Boss { get; protected set; }

	public UniqueRandomPool<Type> AdventurePool { get; set; } = new UniqueRandomPool<Type>();

	public UniqueRandomPool<string> EnemyPoolAct1 { get; set; } = new UniqueRandomPool<string>(fallback: true);

	public UniqueRandomPool<string> EnemyPoolAct2 { get; set; } = new UniqueRandomPool<string>(fallback: true);

	public UniqueRandomPool<string> EnemyPoolAct3 { get; set; } = new UniqueRandomPool<string>(fallback: true);

	public UniqueRandomPool<string> EliteEnemyPool { get; set; } = new UniqueRandomPool<string>(fallback: true);

	public RepeatableRandomPool<string> BossPool { get; set; } = new RepeatableRandomPool<string>();

	protected RepeatableRandomPool<StationType> UnknownStationPool { get; set; } = new RepeatableRandomPool<StationType>();

	public List<Type> AdventureHistory { get; } = new List<Type>();

	public HashSet<string> ExtraFlags { get; internal set; } = new HashSet<string>();

	protected IDictionary<EnemyType, int> EnemyPowerRewards { get; set; } = new Dictionary<EnemyType, int>();

	protected IDictionary<StationType, int> StationPowerRewards { get; set; } = new Dictionary<StationType, int>();

	protected ExhibitWeightTable ShopExhibitWeightTable { get; set; } = new ExhibitWeightTable(new RarityWeightTable(1f, 1f, 1f, 0f), new AppearanceWeightTable(1f, 1f, 0f, 0f));

	protected ExhibitWeightTable ShopExhibitWeightTableShopOnly { get; set; } = AppearanceWeightTable.OnlyShopOnly;

	protected ExhibitWeightTable EliteEnemyExhibitWeightTable { get; set; } = new AppearanceWeightTable(1f, 0f, 1f, 0f);

	protected ExhibitWeightTable SupplyExhibitWeightTable { get; set; } = ExhibitWeightTable.AllOnes;

	protected CardWeightTable DrinkTeaAdditionalCardWeight { get; set; } = CardWeightTable.WithoutTool;

	public float CardUpgradedChance { get; protected internal set; }

	protected CardWeightTable EnemyCardWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable EnemyCardCharaWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable EnemyCardFriendWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable EnemyCardNeutralWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable EliteEnemyCardWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable EliteEnemyCardCharaWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable EliteEnemyCardFriendWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable EliteEnemyCardNeutralWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable BossCardWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable BossCardCharaWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable BossCardFriendWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable BossCardNeutralWeight { get; set; } = CardWeightTable.WithoutTool;

	protected CardWeightTable ShopNormalAtkWeight { get; set; } = CardWeightTable.ShopAtk;

	protected CardWeightTable ShopNormalDefWeight { get; set; } = CardWeightTable.ShopDef;

	protected CardWeightTable ShopNormalSklWeight { get; set; } = CardWeightTable.ShopSkl;

	protected CardWeightTable ShopNormalAblWeight { get; set; } = CardWeightTable.ShopAbl;

	protected CardWeightTable ShopToolCardWeight { get; set; } = CardWeightTable.OnlyTool;

	public override void Relocalize()
	{
		TypeFactory<Stage>.Localize(this);
	}

	public override void Initialize()
	{
		base.Initialize();
		Config = StageConfig.FromId(Id);
		if (Config == null)
		{
			throw new InvalidDataException("Cannot find stage config for <" + Id + ">");
		}
	}

	public Stage AsNormalFinal()
	{
		IsNormalFinalStage = true;
		return this;
	}

	public Stage AsTrueEndFinal()
	{
		IsTrueEndFinalStage = true;
		return this;
	}

	internal void Enter()
	{
		OnEnter();
	}

	protected void OnEnter()
	{
	}

	public virtual void InitExtraFlags(ProfileSaveData userProfile)
	{
	}

	public virtual GameMap CreateMapAndBoss()
	{
		RandomGen rng = new RandomGen(MapSeed);
		string text = BossPool.SampleOrDefault(rng);
		if (text != null)
		{
			Boss = Library.GetEnemyGroupEntry(text);
		}
		else if (!IsSelectingBoss)
		{
			throw new InvalidOperationException("Cannot generate non-boss-selecting stage '" + GetType().Name + "' map with empty boss pool");
		}
		return GameMap.CreateNormalMap(rng, Boss?.Id, IsSelectingBoss);
	}

	public virtual void SetBoss(string enemyGroupName)
	{
		if (Boss != null)
		{
			throw new InvalidOperationException(DebugName + " already has boss '" + Boss.Id + "', tried setting to '" + enemyGroupName + "'");
		}
		Boss = Library.GetEnemyGroupEntry(enemyGroupName);
		SelectedBoss = enemyGroupName;
	}

	public Station CreateStation(MapNode node)
	{
		StationType type = ((node.StationType == StationType.Unknown) ? GetUnknownStationType() : node.StationType);
		return CreateStationFromType(node, type);
	}

	internal Station CreateStationFromType(MapNode node, StationType type)
	{
		Station station = Station.Create(type);
		if (station is BossStation bossStation)
		{
			if (Boss == null)
			{
				Debug.LogError("Stage has no boss.");
			}
			else
			{
				bossStation.BossId = Boss.Id;
			}
		}
		station.GameRun = GameRun;
		station.Stage = this;
		station.Level = node.X;
		station.Act = node.Act;
		if (node.AdjacencyList.Empty())
		{
			station.IsStageEnd = true;
			if (IsTrueEndFinalStage)
			{
				station.IsTrueEnd = true;
			}
			else if (IsNormalFinalStage)
			{
				station.IsNormalEnd = true;
			}
		}
		return station;
	}

	public virtual Type GetAdventure()
	{
		UniqueRandomPool<Type> uniqueRandomPool = new UniqueRandomPool<Type>();
		foreach (var (type2, num2) in AdventurePool.ToList())
		{
			if (GameRun.AdventureHistory.Contains(type2))
			{
				Debug.Log("[Stage: " + DebugName + "] Removing duplicated adventure " + type2.Name);
				AdventurePool.Remove(type2);
			}
			else
			{
				uniqueRandomPool.Add(type2, Library.WeightForAdventure(type2, GameRun) * num2);
			}
		}
		if (uniqueRandomPool.IsEmpty)
		{
			return typeof(FakeAdventure);
		}
		Type type3 = uniqueRandomPool.Sample(GameRun.StationRng);
		AdventurePool.Remove(type3);
		return type3;
	}

	public virtual Card[] GetShopNormalCards(int count)
	{
		return GameRun.GetShopCards(ShopNormalAtkWeight, ShopNormalDefWeight, ShopNormalSklWeight, ShopNormalAblWeight, count);
	}

	public virtual Card[] GetShopToolCards(int count)
	{
		return GameRun.GetShopToolCards(ShopToolCardWeight, count);
	}

	public virtual Exhibit GetShopExhibit(bool shopOnly)
	{
		return GameRun.RollNormalExhibit(GameRun.ExhibitRng, shopOnly ? ShopExhibitWeightTableShopOnly : ShopExhibitWeightTable, GetSentinelExhibit);
	}

	public virtual Exhibit GetEliteEnemyExhibit()
	{
		return GameRun.RollNormalExhibit(GameRun.ExhibitRng, EliteEnemyExhibitWeightTable, GetSentinelExhibit);
	}

	public virtual Exhibit GetSupplyExhibit()
	{
		return GameRun.RollNormalExhibit(GameRun.ExhibitRng, SupplyExhibitWeightTable, GetSentinelExhibit);
	}

	public virtual Exhibit GetNeutralShiningExhibit()
	{
		return GameRun.RollShiningExhibit(GameRun.ExhibitRng, GetSentinelExhibit, (ExhibitConfig config) => string.IsNullOrWhiteSpace(config.Owner));
	}

	public virtual Exhibit RollExhibitInAdventure(ExhibitWeightTable weightTable, [MaybeNull] Predicate<ExhibitConfig> filter = null)
	{
		return GameRun.RollNormalExhibit(GameRun.ExhibitRng, weightTable, GetSentinelExhibit, filter);
	}

	[return: MaybeNull]
	internal Exhibit GetSentinelExhibit()
	{
		if (SentinelExhibitType == null)
		{
			throw new InvalidOperationException("[Stage: " + DebugName + "] Has no sentinal exhibit");
		}
		Exhibit exhibit = Library.CreateExhibit(SentinelExhibitType);
		if (!exhibit.Config.IsSentinel)
		{
			Debug.LogError("[Stage: " + DebugName + "] Sentinal exhibit " + exhibit.DebugName + " is not sentinal in config");
		}
		return exhibit;
	}

	public virtual Exhibit[] GetBossExhibits()
	{
		if (Boss == null)
		{
			Debug.LogError("Stage has no boss, thus cannot get boss exhibits");
			return Array.Empty<Exhibit>();
		}
		return GameRun.RollBossExhibits(GameRun.ExhibitRng, Boss.Id, Boss.RollBossExhibit, Fallback);
		Exhibit Fallback()
		{
			return GameRun.RollNormalExhibit(GameRun.ExhibitRng, ExhibitWeightTable.AllOnes, GetSentinelExhibit, (ExhibitConfig config) => string.IsNullOrWhiteSpace(config.Owner));
		}
	}

	public virtual StationReward GetDrinkTeaCardReward()
	{
		return StationReward.CreateCards(GameRun.GetRewardCards(EnemyCardCharaWeight, EnemyCardFriendWeight, EnemyCardNeutralWeight, DrinkTeaAdditionalCardWeight, GameRun.RewardCardCount));
	}

	public virtual StationReward GetEnemyCardReward()
	{
		return StationReward.CreateCards(GameRun.GetRewardCards(EnemyCardCharaWeight, EnemyCardFriendWeight, EnemyCardNeutralWeight, EnemyCardWeight, GameRun.RewardCardCount));
	}

	public virtual StationReward GetEliteEnemyCardReward()
	{
		return StationReward.CreateCards(GameRun.GetRewardCards(EliteEnemyCardCharaWeight, EliteEnemyCardFriendWeight, EliteEnemyCardNeutralWeight, EliteEnemyCardWeight, GameRun.RewardCardCount));
	}

	public virtual StationReward GetBossCardReward()
	{
		return StationReward.CreateCards(GameRun.GetRewardCards(BossCardCharaWeight, BossCardFriendWeight, BossCardNeutralWeight, BossCardWeight, GameRun.RewardCardCount, isBossReward: true));
	}

	public virtual EnemyGroupEntry GetEnemies(Station station)
	{
		return Library.GetEnemyGroupEntry(station.Act switch
		{
			1 => EnemyPoolAct1.Sample(GameRun.StationRng), 
			2 => EnemyPoolAct2.Sample(GameRun.StationRng), 
			3 => EnemyPoolAct3.Sample(GameRun.StationRng), 
			_ => throw new ArgumentOutOfRangeException("Act"), 
		});
	}

	public virtual EnemyGroupEntry GetEliteEnemies(Station station)
	{
		return Library.GetEnemyGroupEntry(EliteEnemyPool.Sample(GameRun.StationRng));
	}

	public virtual EnemyGroupEntry GetBoss()
	{
		return Boss;
	}

	public virtual int GetPowerRewardFor(EnemyType type)
	{
		if (!EnemyPowerRewards.TryGetValue(type, out var value))
		{
			return 0;
		}
		return value;
	}

	public virtual int GetPowerRewardFor(StationType type)
	{
		if (!StationPowerRewards.TryGetValue(type, out var value))
		{
			return 0;
		}
		return value;
	}

	public virtual StationType GetUnknownStationType()
	{
		return UnknownStationPool.Sample(GameRun.StationRng);
	}
}
