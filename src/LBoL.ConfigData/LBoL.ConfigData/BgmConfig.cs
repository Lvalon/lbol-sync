using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class BgmConfig
{
	private static BgmConfig[] _data = Array.Empty<BgmConfig>();

	private static Dictionary<string, BgmConfig> _IDTable = _data.ToDictionary((BgmConfig elem) => elem.ID);

	public string ID { get; private set; }

	public int No { get; private set; }

	public string Name { get; private set; }

	public string Folder { get; private set; }

	public string Path { get; private set; }

	public float Volume { get; private set; }

	public float? LoopStart { get; private set; }

	public float? LoopEnd { get; private set; }

	public float? ExtraDelay { get; private set; }

	public string TrackName { get; private set; }

	public string Artist { get; private set; }

	public string Original { get; private set; }

	public string Comment { get; private set; }

	private BgmConfig(string ID, int No, string Name, string Folder, string Path, float Volume, float? LoopStart, float? LoopEnd, float? ExtraDelay, string TrackName, string Artist, string Original, string Comment)
	{
		this.ID = ID;
		this.No = No;
		this.Name = Name;
		this.Folder = Folder;
		this.Path = Path;
		this.Volume = Volume;
		this.LoopStart = LoopStart;
		this.LoopEnd = LoopEnd;
		this.ExtraDelay = ExtraDelay;
		this.TrackName = TrackName;
		this.Artist = Artist;
		this.Original = Original;
		this.Comment = Comment;
	}

	public static IReadOnlyList<BgmConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static BgmConfig FromID(string ID)
	{
		ConfigDataManager.Initialize();
		BgmConfig value;
		return (!_IDTable.TryGetValue(ID, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{BgmConfig ID=" + ConfigDataManager.System_String.ToString(ID) + ", No=" + ConfigDataManager.System_Int32.ToString(No) + ", Name=" + ConfigDataManager.System_String.ToString(Name) + ", Folder=" + ConfigDataManager.System_String.ToString(Folder) + ", Path=" + ConfigDataManager.System_String.ToString(Path) + ", Volume=" + ConfigDataManager.System_Single.ToString(Volume) + ", LoopStart=" + ((!LoopStart.HasValue) ? "null" : ConfigDataManager.System_Single.ToString(LoopStart.Value)) + ", LoopEnd=" + ((!LoopEnd.HasValue) ? "null" : ConfigDataManager.System_Single.ToString(LoopEnd.Value)) + ", ExtraDelay=" + ((!ExtraDelay.HasValue) ? "null" : ConfigDataManager.System_Single.ToString(ExtraDelay.Value)) + ", TrackName=" + ConfigDataManager.System_String.ToString(TrackName) + ", Artist=" + ConfigDataManager.System_String.ToString(Artist) + ", Original=" + ConfigDataManager.System_String.ToString(Original) + ", Comment=" + ConfigDataManager.System_String.ToString(Comment) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		BgmConfig[] array = new BgmConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new BgmConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader), (!binaryReader.ReadBoolean()) ? ((float?)null) : new float?(ConfigDataManager.System_Single.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((float?)null) : new float?(ConfigDataManager.System_Single.ReadFrom(binaryReader)), (!binaryReader.ReadBoolean()) ? ((float?)null) : new float?(ConfigDataManager.System_Single.ReadFrom(binaryReader)), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader));
		}
		_data = array;
		_IDTable = _data.ToDictionary((BgmConfig elem) => elem.ID);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/BgmConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load BgmConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'BgmConfig', please reimport config data");
		}
	}
}
