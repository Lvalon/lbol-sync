using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class LibraryClassConfig
{
	private static LibraryClassConfig[] _data = Array.Empty<LibraryClassConfig>();

	private static Dictionary<string, LibraryClassConfig> _IdTable = _data.ToDictionary((LibraryClassConfig elem) => elem.Id);

	public string Id { get; private set; }

	public int Order { get; private set; }

	private LibraryClassConfig(string Id, int Order)
	{
		this.Id = Id;
		this.Order = Order;
	}

	public static IReadOnlyList<LibraryClassConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static LibraryClassConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		LibraryClassConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{LibraryClassConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", Order=" + ConfigDataManager.System_Int32.ToString(Order) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		LibraryClassConfig[] array = new LibraryClassConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new LibraryClassConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((LibraryClassConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/LibraryClassConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load LibraryClassConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'LibraryClassConfig', please reimport config data");
		}
	}
}
