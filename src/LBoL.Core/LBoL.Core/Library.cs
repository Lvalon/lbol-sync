using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using Cysharp.Threading.Tasks;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core.Adventures;
using LBoL.Core.Cards;
using LBoL.Core.GapOptions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core;

public static class Library
{
	private static bool _registered;

	private static Dictionary<Type, IExhibitWeighter> _exhibitWeighterTable;

	private static Dictionary<Type, IAdventureWeighter> _adventureWeighterTable;

	private static void RegisterTypes<T>(IDictionary<string, Assembly> asmTable) where T : class
	{
		RegisterAssembly<T>(asmTable, "LBoL.Core");
		RegisterAssembly<T>(asmTable, "LBoL.EntityLib");
		RegisterAssembly<T>(asmTable, "LBoL." + typeof(T).Name + "s");
	}

	private static void RegisterAssembly<T>(IDictionary<string, Assembly> asmTable, string assemblyName) where T : class
	{
		if (asmTable.TryGetValue(assemblyName, out var value))
		{
			RegisterAssembly<T>(value);
		}
	}

	private static void RegisterAssembly<T>(Assembly assembly) where T : class
	{
		TypeFactory<T>.RegisterAssembly(assembly);
	}

	public static async UniTask RegisterAllAsync()
	{
		if (_registered)
		{
			return;
		}
		Dictionary<string, Assembly> asmTable = (from asm in AppDomain.CurrentDomain.GetAssemblies()
			where !asm.IsDynamic
			group asm by asm.GetName().Name into grp
			select (name: grp.Key, value: grp.First())).ToDictionary(((string name, Assembly value) kv) => kv.name, ((string name, Assembly value) kv) => kv.value);
		await UniTask.WhenAll(UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<Stage>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<Card>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<UltimateSkill>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<Exhibit>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<PlayerUnit>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<EnemyUnit>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<StatusEffect>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<Doll>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<GapOption>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<Intention>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<Adventure>(asmTable);
		}), UniTask.RunOnThreadPool(() =>
		{
			RegisterTypes<JadeBox>(asmTable);
		}));
		_exhibitWeighterTable = new Dictionary<Type, IExhibitWeighter>();
		foreach (Type allType in TypeFactory<Exhibit>.AllTypes)
		{
			IExhibitWeighter exhibitWeighter = allType.GetCustomAttribute<ExhibitInfoAttribute>()?.CreateWeighter();
			if (exhibitWeighter != null)
			{
				_exhibitWeighterTable.Add(allType, exhibitWeighter);
			}
		}
		Dictionary<Type, IAdventureWeighter> dictionary = new Dictionary<Type, IAdventureWeighter>();
		_adventureWeighterTable = new Dictionary<Type, IAdventureWeighter>();
		foreach (Type allType2 in TypeFactory<Adventure>.AllTypes)
		{
			AdventureInfoAttribute customAttribute = allType2.GetCustomAttribute<AdventureInfoAttribute>();
			if ((object)customAttribute?.WeighterType != null)
			{
				Type weighterType = customAttribute.WeighterType;
				if (!dictionary.TryGetValue(weighterType, out var value))
				{
					value = (IAdventureWeighter)Activator.CreateInstance(weighterType);
					dictionary.Add(weighterType, value);
				}
				_adventureWeighterTable.Add(allType2, value);
			}
		}
		_registered = true;
	}

	public static T CreateStage<T>() where T : Stage
	{
		return TypeFactory<Stage>.CreateInstance<T>();
	}

	public static Stage CreateStage(Type stageType)
	{
		return TypeFactory<Stage>.CreateInstance(stageType);
	}

	public static Stage CreateStage(string name)
	{
		return TypeFactory<Stage>.CreateInstance(name);
	}

	public static T CreateCard<T>() where T : Card
	{
		return TypeFactory<Card>.CreateInstance<T>();
	}

	public static Card CreateCard(Type cardType)
	{
		return TypeFactory<Card>.CreateInstance(cardType);
	}

	public static Card CreateCard(string name)
	{
		if (name.Length > 0 && name.Last() == '+')
		{
			Card card = TypeFactory<Card>.CreateInstance(name.Substring(0, name.Length - 1));
			card.Upgrade();
			return card;
		}
		return TypeFactory<Card>.CreateInstance(name);
	}

	public static T CreateCard<T>(bool upgraded) where T : Card
	{
		T val = TypeFactory<Card>.CreateInstance<T>();
		if (upgraded)
		{
			val.Upgrade();
		}
		return val;
	}

	public static Card CreateCard(Type cardType, bool upgraded)
	{
		Card card = TypeFactory<Card>.CreateInstance(cardType);
		if (upgraded)
		{
			card.Upgrade();
		}
		return card;
	}

	public static Card CreateCard(string name, bool upgraded, int? upgradeCounter = null)
	{
		Card card = TypeFactory<Card>.CreateInstance(name);
		if (upgraded)
		{
			if (card.CanUpgrade)
			{
				card.Upgrade();
				if (upgradeCounter.HasValue && upgradeCounter.GetValueOrDefault() > 0)
				{
					card.UpgradeCounter = upgradeCounter;
				}
			}
			else
			{
				Debug.LogError($"[Library] Cannot create upgraded version of non-upgradable card {card.DebugName} (IsUpgraded={card.IsUpgraded})");
			}
		}
		return card;
	}

	public static Card TryCreateCard(string name, bool upgraded, int? upgradeCounter = null)
	{
		Card card = TypeFactory<Card>.TryCreateInstance(name);
		if (card == null)
		{
			return null;
		}
		if (upgraded)
		{
			if (card.CanUpgrade)
			{
				card.Upgrade();
				if (upgradeCounter.HasValue && upgradeCounter.GetValueOrDefault() > 0)
				{
					card.UpgradeCounter = upgradeCounter;
				}
			}
			else
			{
				Debug.LogError($"[Library] Cannot create upgraded version of non-upgradable card {card.DebugName} (IsUpgraded={card.IsUpgraded})");
			}
		}
		return card;
	}

	public static IEnumerable<T> CreateCards<T>(int count, bool upgraded = false) where T : Card
	{
		T[] array = new T[count];
		for (int i = 0; i < count; i++)
		{
			array[i] = CreateCard<T>(upgraded);
		}
		return array;
	}

	public static T CreateUs<T>() where T : UltimateSkill
	{
		return TypeFactory<UltimateSkill>.CreateInstance<T>();
	}

	public static UltimateSkill CreateUs(Type usType)
	{
		return TypeFactory<UltimateSkill>.CreateInstance(usType);
	}

	public static UltimateSkill CreateUs(string name)
	{
		return TypeFactory<UltimateSkill>.CreateInstance(name);
	}

	public static UltimateSkill TryCreateUs(string name)
	{
		return TypeFactory<UltimateSkill>.TryCreateInstance(name);
	}

	public static T CreateExhibit<T>() where T : Exhibit
	{
		return TypeFactory<Exhibit>.CreateInstance<T>();
	}

	public static Exhibit CreateExhibit(Type exhibitType)
	{
		return TypeFactory<Exhibit>.CreateInstance(exhibitType);
	}

	public static Exhibit CreateExhibit(string name)
	{
		return TypeFactory<Exhibit>.CreateInstance(name);
	}

	public static Exhibit TryCreateExhibit(string name)
	{
		return TypeFactory<Exhibit>.TryCreateInstance(name);
	}

	public static T CreateJadeBox<T>() where T : JadeBox
	{
		return TypeFactory<JadeBox>.CreateInstance<T>();
	}

	public static JadeBox CreateJadeBox(Type jadeBoxType)
	{
		return TypeFactory<JadeBox>.CreateInstance(jadeBoxType);
	}

	public static JadeBox CreateJadeBox(string name)
	{
		return TypeFactory<JadeBox>.CreateInstance(name);
	}

	public static JadeBox TryCreateJadeBox(string name)
	{
		return TypeFactory<JadeBox>.TryCreateInstance(name);
	}

	public static T CreatePlayerUnit<T>() where T : PlayerUnit
	{
		return TypeFactory<PlayerUnit>.CreateInstance<T>();
	}

	public static PlayerUnit CreatePlayerUnit(Type playerUnitType)
	{
		return TypeFactory<PlayerUnit>.CreateInstance(playerUnitType);
	}

	public static PlayerUnit CreatePlayerUnit(string name)
	{
		return TypeFactory<PlayerUnit>.CreateInstance(name);
	}

	public static PlayerUnit TryCreatePlayerUnit(string name)
	{
		return TypeFactory<PlayerUnit>.TryCreateInstance(name);
	}

	public static T CreateEnemyUnit<T>() where T : EnemyUnit
	{
		return TypeFactory<EnemyUnit>.CreateInstance<T>();
	}

	public static EnemyUnit CreateEnemyUnit(Type enemyUnitType)
	{
		return TypeFactory<EnemyUnit>.CreateInstance(enemyUnitType);
	}

	public static EnemyUnit CreateEnemyUnit(string name)
	{
		return TypeFactory<EnemyUnit>.CreateInstance(name);
	}

	public static EnemyUnit TryCreateEnemyUnit(string name)
	{
		return TypeFactory<EnemyUnit>.TryCreateInstance(name);
	}

	public static T CreateStatusEffect<T>() where T : StatusEffect
	{
		return TypeFactory<StatusEffect>.CreateInstance<T>();
	}

	public static StatusEffect CreateStatusEffect(Type statusEffectType)
	{
		return TypeFactory<StatusEffect>.CreateInstance(statusEffectType);
	}

	public static StatusEffect CreateStatusEffect(string name)
	{
		return TypeFactory<StatusEffect>.CreateInstance(name);
	}

	public static StatusEffect TryCreateStatusEffect(string name)
	{
		return TypeFactory<StatusEffect>.TryCreateInstance(name);
	}

	public static T CreateDoll<T>() where T : Doll
	{
		return TypeFactory<Doll>.CreateInstance<T>();
	}

	public static Doll CreateDoll(Type dollType)
	{
		return TypeFactory<Doll>.CreateInstance(dollType);
	}

	public static Doll CreateDoll(string id)
	{
		return TypeFactory<Doll>.CreateInstance(id);
	}

	public static Doll TryCreate(string id)
	{
		return TypeFactory<Doll>.TryCreateInstance(id);
	}

	public static T CreateGapOption<T>() where T : GapOption
	{
		return TypeFactory<GapOption>.CreateInstance<T>();
	}

	public static GapOption CreateGapOption(Type gapOptionType)
	{
		return TypeFactory<GapOption>.CreateInstance(gapOptionType);
	}

	public static GapOption CreateGapOption(string name)
	{
		return TypeFactory<GapOption>.CreateInstance(name);
	}

	public static T CreateIntention<T>() where T : Intention
	{
		return TypeFactory<Intention>.CreateInstance<T>();
	}

	public static Intention CreateIntention(Type intentionType)
	{
		return TypeFactory<Intention>.CreateInstance(intentionType);
	}

	public static Intention CreateIntention(string name)
	{
		return TypeFactory<Intention>.CreateInstance(name);
	}

	public static T CreateAdventure<T>() where T : Adventure
	{
		return TypeFactory<Adventure>.CreateInstance<T>();
	}

	public static Adventure CreateAdventure(Type adventureType)
	{
		return TypeFactory<Adventure>.CreateInstance(adventureType);
	}

	public static Adventure CreateAdventure(string name)
	{
		return TypeFactory<Adventure>.CreateInstance(name);
	}

	public static Adventure TryCreateAdventure(string name)
	{
		return TypeFactory<Adventure>.TryCreateInstance(name);
	}

	public static float WeightForExhibit(Type type, GameRunController gameRun)
	{
		if (_exhibitWeighterTable.TryGetValue(type, out var value))
		{
			return value.WeightFor(type, gameRun);
		}
		return 1f;
	}

	public static float WeightForAdventure(Type type, GameRunController gameRun)
	{
		if (_adventureWeighterTable.TryGetValue(type, out var value))
		{
			return value.WeightFor(type, gameRun);
		}
		return 1f;
	}

	public static EnemyGroupEntry CreateEnemyGroupEntryFromConfig(EnemyGroupConfig config)
	{
		EnemyGroupEntry enemyGroupEntry = new EnemyGroupEntry(config);
		foreach (var (rootIndex, text) in config.Enemies.WithIndices())
		{
			if (text != "Empty")
			{
				enemyGroupEntry.Add(TypeFactory<EnemyUnit>.GetType(text), rootIndex);
			}
		}
		return enemyGroupEntry;
	}

	public static EnemyGroupEntry TryGetEnemyGroupEntry(string id)
	{
		EnemyGroupConfig enemyGroupConfig = EnemyGroupConfig.FromId(id);
		if (enemyGroupConfig != null)
		{
			return CreateEnemyGroupEntryFromConfig(enemyGroupConfig);
		}
		return null;
	}

	public static EnemyGroupEntry GetEnemyGroupEntry(string id)
	{
		return CreateEnemyGroupEntryFromConfig(EnemyGroupConfig.FromId(id) ?? throw new InvalidDataException("Cannot get enemy group entry '" + id + "'"));
	}

	public static EnemyGroup GenerateEnemyGroup(GameRunController gameRun, string name)
	{
		return GetEnemyGroupEntry(name).Generate(gameRun);
	}

	public static async UniTask ReloadLocalizationsAsync()
	{
		await UniTask.WhenAll(TypeFactory<Stage>.ReloadLocalizationTableAsync(), TypeFactory<Card>.ReloadLocalizationTableAsync(), TypeFactory<UltimateSkill>.ReloadLocalizationTableAsync(), TypeFactory<PlayerUnit>.ReloadLocalizationTableAsync(), TypeFactory<EnemyUnit>.ReloadLocalizationTableAsync(), TypeFactory<StatusEffect>.ReloadLocalizationTableAsync(), TypeFactory<Doll>.ReloadLocalizationTableAsync(), TypeFactory<Exhibit>.ReloadLocalizationTableAsync(), TypeFactory<GapOption>.ReloadLocalizationTableAsync(), TypeFactory<Intention>.ReloadLocalizationTableAsync(), TypeFactory<Adventure>.ReloadLocalizationTableAsync(), TypeFactory<JadeBox>.ReloadLocalizationTableAsync());
	}

	public static PlayerUnit[] GetSelectablePlayers()
	{
		return (from config in PlayerUnitConfig.AllConfig()
			where config.IsSelectable
			select CreatePlayerUnit(config.Id)).ToArray();
	}

	internal static IEnumerable<string> EnumerateOpponentIds()
	{
		foreach (EnemyUnitConfig item in EnemyUnitConfig.AllConfig())
		{
			if (item.IsPreludeOpponent)
			{
				yield return item.Id;
			}
		}
	}

	public static IEnumerable<(Type cardType, CardConfig config)> EnumerateCardTypes()
	{
		foreach (Type allType in TypeFactory<Card>.AllTypes)
		{
			CardConfig cardConfig = CardConfig.FromId(allType.Name);
			if (cardConfig != null)
			{
				yield return (cardType: allType, config: cardConfig);
			}
			else
			{
				Debug.LogError("[Library] card config for '" + allType.Name + "' not found");
			}
		}
	}

	public static IEnumerable<(Type exhibitType, ExhibitConfig config)> EnumerateExhibitTypes()
	{
		foreach (Type allType in TypeFactory<Exhibit>.AllTypes)
		{
			ExhibitConfig exhibitConfig = ExhibitConfig.FromId(allType.Name);
			if (exhibitConfig != null)
			{
				yield return (exhibitType: allType, config: exhibitConfig);
			}
			else
			{
				Debug.LogError("[Library] exhibit config for '" + allType.Name + "' not found");
			}
		}
	}

	public static IEnumerable<(Type statusEffectType, StatusEffectConfig config)> EnumerateStatusEffectTypes()
	{
		foreach (Type allType in TypeFactory<StatusEffect>.AllTypes)
		{
			StatusEffectConfig statusEffectConfig = StatusEffectConfig.FromId(allType.Name);
			if (statusEffectConfig != null)
			{
				yield return (statusEffectType: allType, config: statusEffectConfig);
			}
			else
			{
				Debug.LogError("[Library] status-effect config for '" + allType.Name + "' not found");
			}
		}
	}

	public static IEnumerable<(Type enemyUnitType, EnemyUnitConfig config)> EnumerateEnemyUnitTypes()
	{
		foreach (Type allType in TypeFactory<EnemyUnit>.AllTypes)
		{
			EnemyUnitConfig enemyUnitConfig = EnemyUnitConfig.FromId(allType.Name);
			if (enemyUnitConfig != null)
			{
				yield return (enemyUnitType: allType, config: enemyUnitConfig);
			}
			else
			{
				Debug.LogError("[Library] enemy config for '" + allType.Name + "' not found");
			}
		}
	}

	internal static IEnumerable<(Type, CardConfig)> EnumerateRollableCardTypes(int unlockLevel)
	{
		foreach (CardConfig item in CardConfig.AllConfig())
		{
			CardType type = item.Type;
			if (type != CardType.Misfortune && type != CardType.Status && type != CardType.Unknown && unlockLevel >= ExpHelper.GetCardUnlockLevel(item.Id))
			{
				Type type2 = TypeFactory<Card>.TryGetType(item.Id);
				if ((object)type2 != null)
				{
					yield return (type2, item);
				}
			}
		}
	}

	internal static IEnumerable<(Type, ExhibitConfig)> EnumerateRollableExhibitTypes(int unlockLevel)
	{
		foreach (ExhibitConfig item in ExhibitConfig.AllConfig())
		{
			if (!item.IsDebug && unlockLevel >= ExpHelper.GetExhibitUnlockLevel(item.Id))
			{
				Type type = TypeFactory<Exhibit>.TryGetType(item.Id);
				if ((object)type != null)
				{
					yield return (type, item);
				}
			}
		}
	}

	public static IEnumerable<EnemyGroupEntry> EnumerateEnemyGroupEntries()
	{
		return Enumerable.Select(EnemyGroupConfig.AllConfig(), CreateEnemyGroupEntryFromConfig);
	}

	public static IEnumerable<Type> EnumerateAdventureTypes()
	{
		return TypeFactory<Adventure>.AllTypes;
	}

	public static IEnumerable<(Type, JadeBoxConfig)> EnumerateJadeBoxTypes()
	{
		foreach (Type allType in TypeFactory<JadeBox>.AllTypes)
		{
			yield return (allType, JadeBoxConfig.FromId(allType.Name));
		}
	}

	internal static IEnumerable<IDisplayWord> InternalEnumerateDisplayWords(GameRunController gameRun, Keyword keyword, IEnumerable<string> initEffects, bool verbose, Keyword? exceptKeywords = null)
	{
		int counter = 0;
		HashSet<string> traveledTypes = new HashSet<string>();
		Keyword traveledKeywords = Keyword.None;
		List<string> initEffectList = null;
		if (initEffects != null)
		{
			initEffectList = initEffects.ToList();
		}
		Queue<IDisplayWord> queue = new Queue<IDisplayWord>();
		foreach (Keyword item in Keywords.EnumerateComponents(keyword))
		{
			KeywordDisplayWord displayWord = Keywords.GetDisplayWord(item);
			if (!displayWord.IsHidden && (!displayWord.IsVerbose || verbose))
			{
				queue.Enqueue(displayWord);
			}
		}
		if (initEffectList != null && initEffectList.Any())
		{
			foreach (string item2 in initEffectList.Distinct())
			{
				StatusEffect statusEffect = TypeFactory<StatusEffect>.CreateInstance(item2);
				if (verbose || !statusEffect.Config.IsVerbose)
				{
					statusEffect.GameRun = gameRun;
					queue.Enqueue(statusEffect);
				}
			}
		}
		while (queue.Count > 0)
		{
			int num = counter + 1;
			counter = num;
			if (counter > 99)
			{
				throw new OverflowException("Too many references, traveled types = [" + ", ".Join(traveledTypes) + "]");
			}
			IDisplayWord front = queue.Dequeue();
			if (exceptKeywords.HasValue)
			{
				Keyword valueOrDefault = exceptKeywords.GetValueOrDefault();
				if (front is KeywordDisplayWord keywordDisplayWord)
				{
					if (!valueOrDefault.HasFlag(keywordDisplayWord.Keyword))
					{
						traveledKeywords |= keywordDisplayWord.Keyword;
						yield return front;
					}
					goto IL_0225;
				}
			}
			yield return front;
			goto IL_0225;
			IL_0225:
			if (!(front is StatusEffect statusEffect2))
			{
				continue;
			}
			traveledTypes.Add(statusEffect2.Id);
			foreach (Keyword item3 in Keywords.EnumerateComponents(statusEffect2.Config.Keywords))
			{
				if (!traveledKeywords.HasFlag(item3))
				{
					traveledKeywords |= item3;
					KeywordDisplayWord displayWord2 = Keywords.GetDisplayWord(item3);
					if (!displayWord2.IsHidden && (!displayWord2.IsVerbose || verbose))
					{
						queue.Enqueue(displayWord2);
					}
				}
			}
			foreach (string relativeEffect in statusEffect2.Config.RelativeEffects)
			{
				if (!traveledTypes.Contains(relativeEffect) && (initEffectList == null || !initEffectList.Contains(relativeEffect)))
				{
					StatusEffect statusEffect3 = TypeFactory<StatusEffect>.CreateInstance(relativeEffect);
					if (verbose || !statusEffect3.Config.IsVerbose)
					{
						statusEffect3.GameRun = gameRun;
						queue.Enqueue(statusEffect3);
					}
				}
			}
		}
	}
}
