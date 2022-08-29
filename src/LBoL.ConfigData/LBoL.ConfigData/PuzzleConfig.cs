using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class PuzzleConfig
{
	private static PuzzleConfig[] _data = Array.Empty<PuzzleConfig>();

	private static Dictionary<string, PuzzleConfig> _IdTable = _data.ToDictionary((PuzzleConfig elem) => elem.Id);

	public string Id { get; private set; }

	private PuzzleConfig(string Id)
	{
		this.Id = Id;
	}

	public override string ToString()
	{
		return "{PuzzleConfig Id=" + ConfigDataManager.System_String.ToString(Id) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		PuzzleConfig[] array = new PuzzleConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new PuzzleConfig(ConfigDataManager.System_String.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((PuzzleConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/PuzzleConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load PuzzleConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'PuzzleConfig', please reimport config data");
		}
	}
}
