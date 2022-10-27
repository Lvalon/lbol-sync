using System.Collections.Generic;
using UnityEngine;

namespace LBoL.Presentation;

public static class ResolutionHelper
{
	private static readonly Vector2Int Aspect = new Vector2Int(16, 9);

	private static readonly List<Vector2Int> _resolutions = new List<Vector2Int>
	{
		new Vector2Int(640, 360),
		new Vector2Int(1280, 720),
		new Vector2Int(1366, 768),
		new Vector2Int(1600, 900),
		new Vector2Int(1920, 1080),
		new Vector2Int(2560, 1440),
		new Vector2Int(3200, 1800),
		new Vector2Int(3840, 2160),
		new Vector2Int(5120, 2880),
		new Vector2Int(7680, 4320)
	};

	public static bool IsValidAspect(Vector2Int size)
	{
		return size.x * Aspect.y == size.y * Aspect.x;
	}

	public static IReadOnlyList<Vector2Int> GetAvailableResolutions()
	{
		DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
		List<Vector2Int> list = new List<Vector2Int>();
		foreach (Vector2Int resolution in _resolutions)
		{
			if (resolution.x <= mainWindowDisplayInfo.width && resolution.y <= mainWindowDisplayInfo.height)
			{
				list.Add(resolution);
			}
		}
		return list.AsReadOnly();
	}
}
