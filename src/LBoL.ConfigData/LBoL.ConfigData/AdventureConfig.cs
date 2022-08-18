using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class AdventureConfig
{
	private static AdventureConfig[] _data = Array.Empty<AdventureConfig>();

	private static Dictionary<string, AdventureConfig> _IdTable = _data.ToDictionary((AdventureConfig elem) => elem.Id);

	public int No { get; private set; }

	public string Id { get; private set; }

	public string HostId { get; private set; }

	public string HostId2 { get; private set; }

	public string HostName { get; private set; }

	public string Title { get; private set; }

	public int Music { get; private set; }

	public bool HideUlt { get; private set; }

	private AdventureConfig(int No, string Id, string HostId, string HostId2, string HostName, string Title, int Music, bool HideUlt)
	{
		this.No = No;
		this.Id = Id;
		this.HostId = HostId;
		this.HostId2 = HostId2;
		this.HostName = HostName;
		this.Title = Title;
		this.Music = Music;
		this.HideUlt = HideUlt;
	}

	public static AdventureConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		AdventureConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{AdventureConfig No=" + ConfigDataManager.System_Int32.ToString(No) + ", Id=" + ConfigDataManager.System_String.ToString(Id) + ", HostId=" + ConfigDataManager.System_String.ToString(HostId) + ", HostId2=" + ConfigDataManager.System_String.ToString(HostId2) + ", HostName=" + ConfigDataManager.System_String.ToString(HostName) + ", Title=" + ConfigDataManager.System_String.ToString(Title) + ", Music=" + ConfigDataManager.System_Int32.ToString(Music) + ", HideUlt=" + ConfigDataManager.System_Boolean.ToString(HideUlt) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		AdventureConfig[] array = new AdventureConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new AdventureConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((AdventureConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/AdventureConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load AdventureConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'AdventureConfig', please reimport config data");
		}
	}
}
