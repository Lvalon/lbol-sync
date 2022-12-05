using System;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using System.Text;
using YamlDotNet.Serialization;

namespace LBoL.Core.SaveData;

public static class SaveDataHelper
{
	private static readonly byte[] Flag = new byte[8] { 76, 66, 79, 76, 83, 65, 86, 69 };

	private static readonly UTF8Encoding Utf8 = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true);

	internal static string DecodeYaml(byte[] bytes)
	{
		if (bytes.Take(Flag.Length).SequenceEqual(Flag))
		{
			byte[] array = bytes.Skip(Flag.Length).Take(4).ToArray();
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(array);
			}
			int num = BitConverter.ToInt32(array, 0);
			bytes = Lzss.Decode(bytes.Skip(Flag.Length + 4)).ToArray();
			if (bytes.Length != num)
			{
				throw new ArgumentException("Decode bytes failed: mismatched size.");
			}
		}
		return Utf8.GetString(bytes);
	}

	internal static byte[] EncodeYaml(string text, bool compress)
	{
		byte[] array = Utf8.GetBytes(text);
		if (compress)
		{
			byte[] bytes = BitConverter.GetBytes(array.Length);
			if (!BitConverter.IsLittleEndian)
			{
				Array.Reverse(bytes);
			}
			array = Flag.Concat(bytes).Concat(Lzss.Encode(array)).ToArray();
		}
		return array;
	}

	private static T Deserialize<T>(byte[] bytes)
	{
		return new DeserializerBuilder().IgnoreUnmatchedProperties().Build().Deserialize<T>(DecodeYaml(bytes));
	}

	private static byte[] Serialize<T>(T saveData, bool compress)
	{
		using StringWriter stringWriter = new StringWriter
		{
			NewLine = "\n"
		};
		new SerializerBuilder().DisableAliases().Build().Serialize(stringWriter, saveData);
		return EncodeYaml(stringWriter.ToString(), compress);
	}

	public static SysSaveData DeserializeSys([NotNull] byte[] bytes)
	{
		return Deserialize<SysSaveData>(bytes);
	}

	public static byte[] SerializeSys([NotNull] SysSaveData data, bool compress)
	{
		return Serialize(data, compress);
	}

	public static ProfileSaveData DeserializeProfile([NotNull] byte[] bytes)
	{
		return Deserialize<ProfileSaveData>(bytes);
	}

	public static byte[] SerializeProfile([NotNull] ProfileSaveData data, bool compress)
	{
		return Serialize(data, compress);
	}

	public static GameRunSaveData DeserializeGameRun([NotNull] byte[] bytes)
	{
		return Deserialize<GameRunSaveData>(bytes);
	}

	public static byte[] SerializeGameRun([NotNull] GameRunSaveData gameRun, bool compress)
	{
		return Serialize(gameRun, compress);
	}

	public static List<GameRunRecordSaveData> DeserializeGameRunHistory([NotNull] byte[] bytes)
	{
		return Deserialize<List<GameRunRecordSaveData>>(bytes);
	}

	public static byte[] SerializeGameRunHistory(IEnumerable<GameRunRecordSaveData> records, bool compress)
	{
		return Serialize(records, compress);
	}
}
