using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class ExpConfig
{
	private static ExpConfig[] _data = Array.Empty<ExpConfig>();

	private static Dictionary<int, ExpConfig> _LevelTable = _data.ToDictionary((ExpConfig elem) => elem.Level);

	public int Level { get; private set; }

	public int Exp { get; private set; }

	public IReadOnlyList<string> UnlockExhibits { get; private set; }

	public IReadOnlyList<string> UnlockCards { get; private set; }

	private ExpConfig(int Level, int Exp, IReadOnlyList<string> UnlockExhibits, IReadOnlyList<string> UnlockCards)
	{
		this.Level = Level;
		this.Exp = Exp;
		this.UnlockExhibits = UnlockExhibits;
		this.UnlockCards = UnlockCards;
	}

	public static IReadOnlyList<ExpConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static ExpConfig FromLevel(int Level)
	{
		ConfigDataManager.Initialize();
		ExpConfig value;
		return (!_LevelTable.TryGetValue(Level, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{ExpConfig Level=" + ConfigDataManager.System_Int32.ToString(Level) + ", Exp=" + ConfigDataManager.System_Int32.ToString(Exp) + ", UnlockExhibits=[" + string.Join(", ", UnlockExhibits.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "], UnlockCards=[" + string.Join(", ", UnlockCards.Select((string v1) => ConfigDataManager.System_String.ToString(v1))) + "]}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		ExpConfig[] array = new ExpConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new ExpConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_String.ReadFrom(r1)));
		}
		_data = array;
		_LevelTable = _data.ToDictionary((ExpConfig elem) => elem.Level);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/ExpConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load ExpConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'ExpConfig', please reimport config data");
		}
	}
}
