using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class SequenceConfig
{
	private static SequenceConfig[] _data = Array.Empty<SequenceConfig>();

	private static Dictionary<string, SequenceConfig> _IdTable = _data.ToDictionary((SequenceConfig elem) => elem.Id);

	public string Id { get; private set; }

	public string Animation { get; private set; }

	public IReadOnlyList<float> KeyTime { get; private set; }

	public IReadOnlyList<float> Speed { get; private set; }

	public float StartTime { get; private set; }

	private SequenceConfig(string Id, string Animation, IReadOnlyList<float> KeyTime, IReadOnlyList<float> Speed, float StartTime)
	{
		this.Id = Id;
		this.Animation = Animation;
		this.KeyTime = KeyTime;
		this.Speed = Speed;
		this.StartTime = StartTime;
	}

	public static IReadOnlyList<SequenceConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static SequenceConfig FromId(string Id)
	{
		ConfigDataManager.Initialize();
		SequenceConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{SequenceConfig Id=" + ConfigDataManager.System_String.ToString(Id) + ", Animation=" + ConfigDataManager.System_String.ToString(Animation) + ", KeyTime=[" + string.Join(", ", KeyTime.Select((float v1) => ConfigDataManager.System_Single.ToString(v1))) + "], Speed=[" + string.Join(", ", Speed.Select((float v1) => ConfigDataManager.System_Single.ToString(v1))) + "], StartTime=" + ConfigDataManager.System_Single.ToString(StartTime) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		SequenceConfig[] array = new SequenceConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new SequenceConfig(ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_Single.ReadFrom(r1)), ConfigDataManager.ReadList(binaryReader, (BinaryReader r1) => ConfigDataManager.System_Single.ReadFrom(r1)), ConfigDataManager.System_Single.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((SequenceConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/SequenceConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load SequenceConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'SequenceConfig', please reimport config data");
		}
	}
}
