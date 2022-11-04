using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Base;
using UnityEngine;

namespace LBoL.Core;

public static class Utils
{
	public static int[] GenerateRandomIndices(int count, int limit, Func<int, int, int> rand)
	{
		int[] array = Enumerable.Range(0, limit).ToArray();
		int[] array2 = new int[count];
		int num = limit;
		for (int i = 0; i < count; i++)
		{
			num--;
			int num2 = rand(0, num);
			array2[i] = array[num2];
			array[num2] = array[num];
		}
		return array2;
	}

	public static int[] GenerateRandomIndices(int count, int limit, RandomGen rng)
	{
		return GenerateRandomIndices(count, limit, rng.NextInt);
	}

	public static GameObject CreateGameObject(Transform parent, string name)
	{
		GameObject gameObject = ((parent is RectTransform) ? new GameObject(name, typeof(RectTransform)) : new GameObject(name));
		gameObject.transform.SetParent(parent, worldPositionStays: false);
		return gameObject;
	}

	public static string ToIso8601Timestamp(DateTime time)
	{
		return (time.Kind switch
		{
			DateTimeKind.Local => time.ToUniversalTime(), 
			DateTimeKind.Utc => time, 
			_ => throw new ArgumentException("Cannot recognize time's kind"), 
		}).ToString("yyyy-MM-ddTHH:mm:ssZ");
	}

	public static bool TryParseIso8601Timestamp(string timestamp, out DateTime result)
	{
		return DateTime.TryParse(timestamp, out result);
	}

	public static string SecondsToHHMMSS(int seconds)
	{
		int num = Math.DivRem(Math.DivRem(seconds, 60, out var result), 60, out var result2);
		return $"{num:00}:{result2:00}:{result:00}";
	}

	public static string GetScenePath(Transform transform)
	{
		if (!transform)
		{
			return "<Error: transform reference missing>";
		}
		List<string> list = new List<string>();
		while (true)
		{
			list.Add(transform.name);
			Transform parent = transform.parent;
			if (parent == null)
			{
				break;
			}
			transform = parent;
		}
		return string.Join('/', Enumerable.Reverse(list));
	}
}
