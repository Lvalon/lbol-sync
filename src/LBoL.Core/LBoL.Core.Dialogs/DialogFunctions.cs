using System;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Text;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core.Adventures;
using LBoL.Core.Stations;
using UnityEngine;
using Yarn;

namespace LBoL.Core.Dialogs;

public class DialogFunctions
{
	private readonly GameRunController _gameRun;

	[DialogFunction("escape")]
	[UsedImplicitly]
	public static string Escape(string s)
	{
		if (string.IsNullOrWhiteSpace(s))
		{
			return "\"" + s + "\"";
		}
		if (s.All((char c2) => !char.IsControl(c2) && !char.IsWhiteSpace(c2) && c2 != '\\' && c2 != '"'))
		{
			return s;
		}
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append('"');
		foreach (char c in s)
		{
			if (c == '\\' || c == '"')
			{
				stringBuilder.Append('\\');
			}
			stringBuilder.Append(c);
		}
		stringBuilder.Append('"');
		return stringBuilder.ToString();
	}

	[DialogFunction("getPlayerId")]
	[UsedImplicitly]
	public string GetPlayerId()
	{
		return GetGameRun().Player.Id;
	}

	[DialogFunction("getPlayerName")]
	[UsedImplicitly]
	public string GetPlayerName()
	{
		return "@PlayerName";
	}

	[DialogFunction("getPlayerShortName")]
	[UsedImplicitly]
	public string GetPlayerShortName()
	{
		return "@PlayerShortName";
	}

	[DialogFunction("hasClearBonus")]
	[UsedImplicitly]
	public bool HasClearBonus()
	{
		return GetGameRun().HasClearBonus;
	}

	[DialogFunction("isEasy")]
	[UsedImplicitly]
	public bool IsEasy()
	{
		return GetGameRun().Difficulty == GameDifficulty.Easy;
	}

	[DialogFunction("isNormal")]
	[UsedImplicitly]
	public bool IsNormal()
	{
		return GetGameRun().Difficulty == GameDifficulty.Normal;
	}

	[DialogFunction("isHard")]
	[UsedImplicitly]
	public bool IsHard()
	{
		return GetGameRun().Difficulty == GameDifficulty.Hard;
	}

	[DialogFunction("isLunatic")]
	[UsedImplicitly]
	public bool IsLunatic()
	{
		return GetGameRun().Difficulty == GameDifficulty.Lunatic;
	}

	[DialogFunction("isAutoSeed")]
	[UsedImplicitly]
	public bool IsAutoSeed()
	{
		return GetGameRun().IsAutoSeed;
	}

	[DialogFunction("hasExhibit")]
	[UsedImplicitly]
	public bool HasExhibit(string id)
	{
		return GetGameRun().Player.HasExhibit(id);
	}

	[DialogFunction("hasTrueEndProvider")]
	[UsedImplicitly]
	public bool HasTrueEndProvider()
	{
		return GetGameRun().TrueEndingProviders.NotEmpty();
	}

	[DialogFunction("trueEndProviderName")]
	[UsedImplicitly]
	public string TrueEndProviderName()
	{
		return GetGameRun().TrueEndingProviders.First().Name;
	}

	[DialogFunction("trueEndBlockerName")]
	[UsedImplicitly]
	public string TrueEndBlockerName()
	{
		return GetGameRun().TrueEndingBlockers.First().Name;
	}

	[DialogFunction("isTrueEndBlocked")]
	public bool IsTrueEndBlocked()
	{
		GameRunController gameRun = GetGameRun();
		if (gameRun.TrueEndingProviders.NotEmpty())
		{
			return gameRun.TrueEndingBlockers.NotEmpty();
		}
		return false;
	}

	[DialogFunction("getMoney")]
	[UsedImplicitly]
	public int GetMoney()
	{
		return GetGameRun().Money;
	}

	[DialogFunction("hasMoney")]
	[UsedImplicitly]
	public bool HasMoney(int money)
	{
		return GetGameRun().Money >= money;
	}

	[DialogFunction("getPower")]
	[UsedImplicitly]
	public int GetPower()
	{
		return GetGameRun().Player.Power;
	}

	[DialogFunction("hasPower")]
	[UsedImplicitly]
	public bool HasPower(int power)
	{
		return GetGameRun().Player.Power >= power;
	}

	[DialogFunction("adventureRandom")]
	[UsedImplicitly]
	public int AdventureRand(int a, int b)
	{
		return GetGameRun().AdventureRng.NextInt(a, b);
	}

	[DialogFunction("getAdventureName")]
	[UsedImplicitly]
	public string GetAdventureName()
	{
		Station currentStation = GetGameRun().CurrentStation;
		Adventure adventure;
		if (currentStation is EntryStation entryStation)
		{
			adventure = entryStation.DebutAdventure;
		}
		else if (currentStation is AdventureStation adventureStation)
		{
			adventure = adventureStation.Adventure;
		}
		else if (currentStation is SelectDebugContentStation selectDebugContentStation)
		{
			adventure = selectDebugContentStation.Adventure;
		}
		else if (currentStation is SupplyStation supplyStation)
		{
			adventure = supplyStation.Adventure;
		}
		else
		{
			adventure = ((!(currentStation is TradeStation tradeStation)) ? null : tradeStation.Adventure);
		}
		Adventure adventure2 = adventure;
		if (adventure2 == null)
		{
			Debug.LogError("Cannot get adventure name for " + currentStation.GetType().Name + ": adventure is null");
			return "<null>";
		}
		return adventure2.GetType().Name;
	}

	[DialogFunction("getStageLevel")]
	[UsedImplicitly]
	public int GetStageLevel()
	{
		return GetGameRun().CurrentStage.Level;
	}

	[DialogFunction("getStationLevel")]
	[UsedImplicitly]
	public int GetStationLevel()
	{
		return GetGameRun().CurrentStation.Level;
	}

	[DialogFunction("hasGameRunFlag")]
	[UsedImplicitly]
	public bool HasGameRunFlag(string flag)
	{
		return GetGameRun().ExtraFlags.Contains(flag);
	}

	private GameRunController GetGameRun()
	{
		if (_gameRun == null)
		{
			throw new InvalidOperationException("Cannot invoke game-run functions without game-run");
		}
		return _gameRun;
	}

	public DialogFunctions(GameRunController gameRun)
	{
		_gameRun = gameRun;
	}

	public Yarn.Library ToLibrary()
	{
		Yarn.Library library = new Yarn.Library();
		MethodInfo[] methods = GetType().GetMethods(BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public);
		foreach (MethodInfo methodInfo in methods)
		{
			DialogFunctionAttribute customAttribute = methodInfo.GetCustomAttribute<DialogFunctionAttribute>();
			if (customAttribute != null)
			{
				library.RegisterFunction(customAttribute.Name, methodInfo.IsStatic ? methodInfo.CreateDelegate(GetEquivalentDelegateTypeFor(methodInfo)) : methodInfo.CreateDelegate(GetEquivalentDelegateTypeFor(methodInfo), this));
			}
		}
		return library;
	}

	private static Type GetEquivalentDelegateTypeFor(MethodInfo methodInfo)
	{
		ParameterInfo[] parameters = methodInfo.GetParameters();
		Type[] array = new Type[parameters.Length + 1];
		for (int i = 0; i < parameters.Length; i++)
		{
			array[i] = parameters[i].ParameterType;
		}
		array[^1] = methodInfo.ReturnType;
		return Expression.GetDelegateType(array);
	}
}
