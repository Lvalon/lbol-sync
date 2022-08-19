using System.Collections.Generic;
using System.IO;
using System.Linq;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using UnityEngine;

namespace LBoL.Core;

public static class ExpHelper
{
	private static int _maxLevel;

	private static int[] _expPerLevel;

	private static int[] _levelMaxExp;

	private static Dictionary<string, int> _cardUnlockLevelTable = new Dictionary<string, int>();

	private static Dictionary<string, int> _exhibitUnlockLevelTable = new Dictionary<string, int>();

	private static bool _initialized;

	public static int MaxLevel
	{
		get
		{
			EnsureInitialized();
			return _levelMaxExp.Length;
		}
	}

	public static int MaxExp
	{
		get
		{
			EnsureInitialized();
			return _levelMaxExp.Last();
		}
	}

	private static void EnsureInitialized()
	{
		if (_initialized)
		{
			return;
		}
		SortedDictionary<int, ExpConfig> sortedDictionary = new SortedDictionary<int, ExpConfig>();
		foreach (ExpConfig item in ExpConfig.AllConfig())
		{
			sortedDictionary.TryAdd(item.Level, item);
		}
		int num = (_maxLevel = sortedDictionary.Count);
		_expPerLevel = new int[num];
		_levelMaxExp = new int[num];
		int num2 = 0;
		for (int i = 0; i < num; i++)
		{
			int num3 = i + 1;
			if (!sortedDictionary.TryGetValue(num3, out var value))
			{
				throw new InvalidDataException($"Cannot find exp-level {num3} data`");
			}
			num2 += value.Exp;
			_expPerLevel[i] = value.Exp;
			_levelMaxExp[i] = num2;
			foreach (string unlockCard in value.UnlockCards)
			{
				if (_cardUnlockLevelTable.TryGetValue(unlockCard, out var value2))
				{
					Debug.LogError($"[ExpConfig] Card {unlockCard} is already in level {value2}");
				}
				else
				{
					_cardUnlockLevelTable.Add(unlockCard, num3);
				}
			}
			foreach (string unlockExhibit in value.UnlockExhibits)
			{
				if (_exhibitUnlockLevelTable.TryGetValue(unlockExhibit, out var value3))
				{
					Debug.LogError($"[ExpConfig] Exhibit {unlockExhibit} is already in level {value3}");
				}
				else
				{
					_exhibitUnlockLevelTable.Add(unlockExhibit, num3);
				}
			}
		}
		_initialized = true;
	}

	public static void DumpExpData()
	{
		EnsureInitialized();
		for (int i = 0; i < _expPerLevel.Length; i++)
		{
			Debug.Log($"Level {i + 1}: {_expPerLevel[i]} (total: {_levelMaxExp[i]}");
		}
	}

	public static int GetLevelForTotalExp(int totalExp)
	{
		EnsureInitialized();
		int result = _levelMaxExp.UpperBound(totalExp);
		_ = _levelMaxExp.Length;
		return result;
	}

	public static int GetExpForLevel(int level)
	{
		EnsureInitialized();
		if (level >= _maxLevel)
		{
			return _expPerLevel[_maxLevel - 1];
		}
		return _expPerLevel[level];
	}

	public static int GetMaxExpForLevel(int level)
	{
		EnsureInitialized();
		if (level < 0)
		{
			return 0;
		}
		if (level >= _maxLevel)
		{
			return 9999999;
		}
		return _levelMaxExp[level];
	}

	public static int GetCardUnlockLevel(string id)
	{
		EnsureInitialized();
		if (!_cardUnlockLevelTable.TryGetValue(id, out var value))
		{
			return -1;
		}
		return value;
	}

	public static int GetExhibitUnlockLevel(string id)
	{
		EnsureInitialized();
		if (!_exhibitUnlockLevelTable.TryGetValue(id, out var value))
		{
			return -1;
		}
		return value;
	}
}
