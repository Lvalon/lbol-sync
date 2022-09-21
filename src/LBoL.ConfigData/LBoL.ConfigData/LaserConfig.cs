using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class LaserConfig
{
	private static LaserConfig[] _data = Array.Empty<LaserConfig>();

	private static Dictionary<string, LaserConfig> _NameTable = _data.ToDictionary((LaserConfig elem) => elem.Name);

	public string Name { get; private set; }

	public string Widget { get; private set; }

	public string LaunchSfx { get; private set; }

	public Vector2 Size { get; private set; }

	public Vector2 Offset { get; private set; }

	public int Start { get; private set; }

	public string HitBody { get; private set; }

	public string HitBodySfx { get; private set; }

	public string HitShield { get; private set; }

	public string HitShieldSfx { get; private set; }

	public string HitBlock { get; private set; }

	public string HitBlockSfx { get; private set; }

	public string Graze { get; private set; }

	public string GrazeSfx { get; private set; }

	private LaserConfig(string Name, string Widget, string LaunchSfx, Vector2 Size, Vector2 Offset, int Start, string HitBody, string HitBodySfx, string HitShield, string HitShieldSfx, string HitBlock, string HitBlockSfx, string Graze, string GrazeSfx)
	{
		this.Name = Name;
		this.Widget = Widget;
		this.LaunchSfx = LaunchSfx;
		this.Size = Size;
		this.Offset = Offset;
		this.Start = Start;
		this.HitBody = HitBody;
		this.HitBodySfx = HitBodySfx;
		this.HitShield = HitShield;
		this.HitShieldSfx = HitShieldSfx;
		this.HitBlock = HitBlock;
		this.HitBlockSfx = HitBlockSfx;
		this.Graze = Graze;
		this.GrazeSfx = GrazeSfx;
	}

	public static IReadOnlyList<LaserConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static LaserConfig FromName(string Name)
	{
		ConfigDataManager.Initialize();
		LaserConfig value;
		return (!_NameTable.TryGetValue(Name, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{LaserConfig Name=" + ConfigDataManager.System_String.ToString(Name) + ", Widget=" + ConfigDataManager.System_String.ToString(Widget) + ", LaunchSfx=" + ConfigDataManager.System_String.ToString(LaunchSfx) + ", Size=" + ConfigDataManager.UnityEngine_Vector2.ToString(Size) + ", Offset=" + ConfigDataManager.UnityEngine_Vector2.ToString(Offset) + ", Start=" + ConfigDataManager.System_Int32.ToString(Start) + ", HitBody=" + ConfigDataManager.System_String.ToString(HitBody) + ", HitBodySfx=" + ConfigDataManager.System_String.ToString(HitBodySfx) + ", HitShield=" + ConfigDataManager.System_String.ToString(HitShield) + ", HitShieldSfx=" + ConfigDataManager.System_String.ToString(HitShieldSfx) + ", HitBlock=" + ConfigDataManager.System_String.ToString(HitBlock) + ", HitBlockSfx=" + ConfigDataManager.System_String.ToString(HitBlockSfx) + ", Graze=" + ConfigDataManager.System_String.ToString(Graze) + ", GrazeSfx=" + ConfigDataManager.System_String.ToString(GrazeSfx) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		LaserConfig[] array = new LaserConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new LaserConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.UnityEngine_Vector2.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader));
		}
		_data = array;
		_NameTable = _data.ToDictionary((LaserConfig elem) => elem.Name);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/LaserConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load LaserConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'LaserConfig', please reimport config data");
		}
	}
}
