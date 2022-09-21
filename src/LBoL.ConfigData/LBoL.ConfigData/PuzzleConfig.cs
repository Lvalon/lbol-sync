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

	public int UnlockLevel { get; private set; }

	private PuzzleConfig(string Id, int UnlockLevel)
	{
		this.Id = Id;
		this.UnlockLevel = UnlockLevel;
	}

	public static IReadOnlyList<PuzzleConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static PuzzleConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		PuzzleConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{PuzzleConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", UnlockLevel=" + ConfigDataManager.System_Int32.ToString(UnlockLevel) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		PuzzleConfig[] array = new PuzzleConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new PuzzleConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader));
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
