using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class StageConfig
{
	private static StageConfig[] _data = Array.Empty<StageConfig>();

	private static Dictionary<string, StageConfig> _IdTable = _data.ToDictionary((StageConfig elem) => elem.Id);

	public string Id { get; private set; }

	public string Name { get; private set; }

	public string Obj0 { get; private set; }

	public string Obj1 { get; private set; }

	public int Level1 { get; private set; }

	public string Obj2 { get; private set; }

	public int Level2 { get; private set; }

	public string Obj3 { get; private set; }

	public int Level3 { get; private set; }

	public string Obj4 { get; private set; }

	public int Level4 { get; private set; }

	private StageConfig(string Id, string Name, string Obj0, string Obj1, int Level1, string Obj2, int Level2, string Obj3, int Level3, string Obj4, int Level4)
	{
		this.Id = Id;
		this.Name = Name;
		this.Obj0 = Obj0;
		this.Obj1 = Obj1;
		this.Level1 = Level1;
		this.Obj2 = Obj2;
		this.Level2 = Level2;
		this.Obj3 = Obj3;
		this.Level3 = Level3;
		this.Obj4 = Obj4;
		this.Level4 = Level4;
	}

	public static IReadOnlyList<StageConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static StageConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		StageConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{StageConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", Name=" + ConfigDataManager.System_String.ToString(Name) + ", Obj0=" + ConfigDataManager.System_String.ToString(Obj0) + ", Obj1=" + ConfigDataManager.System_String.ToString(Obj1) + ", Level1=" + ConfigDataManager.System_Int32.ToString(Level1) + ", Obj2=" + ConfigDataManager.System_String.ToString(Obj2) + ", Level2=" + ConfigDataManager.System_Int32.ToString(Level2) + ", Obj3=" + ConfigDataManager.System_String.ToString(Obj3) + ", Level3=" + ConfigDataManager.System_Int32.ToString(Level3) + ", Obj4=" + ConfigDataManager.System_String.ToString(Obj4) + ", Level4=" + ConfigDataManager.System_Int32.ToString(Level4) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		StageConfig[] array = new StageConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new StageConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((StageConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/StageConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load StageConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'StageConfig', please reimport config data");
		}
	}
}
