using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using LBoL.Core.Helpers;
using UnityEngine;
using YamlDotNet.RepresentationModel;

namespace LBoL.Core;

public static class PuzzleFlags
{
	public static readonly IReadOnlyList<PuzzleFlag> AllPuzzleFlags = (from k in EnumHelper<PuzzleFlag>.GetValues()
		where k > PuzzleFlag.None && k <= PuzzleFlag.NightMana
		select k).ToList().AsReadOnly();

	private static readonly Dictionary<PuzzleFlag, PuzzleFlagDisplayWord> PuzzleFlagTable = new Dictionary<PuzzleFlag, PuzzleFlagDisplayWord>();

	public static async UniTask ReloadAsync()
	{
		PuzzleFlagTable.Clear();
		YamlMappingNode yamlMappingNode;
		try
		{
			yamlMappingNode = await Localization.LoadFileAsync("Puzzle");
		}
		catch (Exception ex)
		{
			Debug.LogError("[Localization] Faild to localize puzzle flag: " + ex.Message);
			yamlMappingNode = new YamlMappingNode();
		}
		foreach (PuzzleFlag allPuzzleFlag in AllPuzzleFlags)
		{
			string text = EnumHelper<PuzzleFlag>.GetName(allPuzzleFlag);
			string source = "<" + text + ".Description>";
			if (yamlMappingNode.Children.TryGetValue(text, out YamlNode value))
			{
				if (value is YamlMappingNode yamlMappingNode2)
				{
					if (yamlMappingNode2.Children.TryGetValue("Name", out YamlNode value2) && value2 is YamlScalarNode yamlScalarNode)
					{
						text = yamlScalarNode.Value;
					}
					if (yamlMappingNode2.Children.TryGetValue("Description", out YamlNode value3) && value3 is YamlScalarNode yamlScalarNode2)
					{
						source = yamlScalarNode2.Value;
					}
				}
				else
				{
					Debug.LogError("[Localization] PuzzleFlag localization for <" + text + "> is not table");
				}
			}
			else
			{
				Debug.LogError("[Localization] PuzzleFlag localization not found for <" + text + ">");
			}
			PuzzleFlagTable.Add(allPuzzleFlag, new PuzzleFlagDisplayWord(allPuzzleFlag, text, StringDecorator.Decorate(source)));
		}
	}

	public static int GetPuzzleLevel(PuzzleFlag puzzle)
	{
		return EnumerateComponents(puzzle).Count();
	}

	public static IEnumerable<PuzzleFlag> EnumerateComponents(PuzzleFlag puzzleFlag)
	{
		return AllPuzzleFlags.Where((PuzzleFlag c) => puzzleFlag.HasFlag(c));
	}

	public static bool IsAll(PuzzleFlag puzzleFlag)
	{
		return AllPuzzleFlags.All((PuzzleFlag f) => puzzleFlag.HasFlag(f));
	}

	public static PuzzleFlag FromComponents(IEnumerable<PuzzleFlag> puzzleFlags)
	{
		return puzzleFlags.Aggregate(PuzzleFlag.None, (PuzzleFlag current, PuzzleFlag flag) => current | flag);
	}

	public static PuzzleFlagDisplayWord GetDisplayWord(PuzzleFlag puzzleFlag)
	{
		if (PuzzleFlagTable.TryGetValue(puzzleFlag, out var value))
		{
			return value;
		}
		Debug.LogError($"Cannot get puzzle flag display word for '{puzzleFlag}'");
		return null;
	}
}
