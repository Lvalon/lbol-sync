using System.IO;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace LBoL.Core.Helpers;

public static class StreamingAssetsHelper
{
	private static string ToAbsolutePath(string relativePath)
	{
		return Path.Combine(Application.streamingAssetsPath, relativePath);
	}

	public static async UniTask<string> ReadAllTextAsync(string relativePath)
	{
		return await File.ReadAllTextAsync(ToAbsolutePath(relativePath));
	}

	public static async UniTask<byte[]> ReadAllBytesAsync(string relativePath)
	{
		return await File.ReadAllBytesAsync(ToAbsolutePath(relativePath));
	}
}
