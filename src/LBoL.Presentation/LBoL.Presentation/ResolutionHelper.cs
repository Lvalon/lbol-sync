using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation;

public static class ResolutionHelper
{
	private static readonly List<Vector2Int> Resolutions = new List<Vector2Int>
	{
		new Vector2Int(640, 360),
		new Vector2Int(960, 540),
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

	private static readonly List<int> FrameRates = new List<int> { 240, 180, 120, 60, 30 };

	public static bool IsValidAspect(Vector2Int size)
	{
		return Resolutions.Contains(size);
	}

	public static IReadOnlyList<Vector2Int> GetAvailableResolutions()
	{
		DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
		List<Vector2Int> list = new List<Vector2Int>();
		foreach (Vector2Int resolution in Resolutions)
		{
			if (resolution.x <= mainWindowDisplayInfo.width && resolution.y <= mainWindowDisplayInfo.height)
			{
				list.Add(resolution);
			}
		}
		return list.AsReadOnly();
	}

	public static IReadOnlyList<FrameSetting> GetAvailableFrameSettings()
	{
		DisplayInfo mainWindowDisplayInfo = Screen.mainWindowDisplayInfo;
		List<FrameSetting> list = new List<FrameSetting>();
		for (int i = 1; i < 4; i++)
		{
			list.Add(new FrameSetting(i, (mainWindowDisplayInfo.refreshRate.value / (double)i).RoundToInt()));
		}
		list.Add(new FrameSetting(0, -1));
		int num = mainWindowDisplayInfo.refreshRate.value.RoundToInt();
		list.Add(new FrameSetting(0, num));
		foreach (int frameRate in FrameRates)
		{
			if (frameRate < num)
			{
				list.Add(new FrameSetting(0, frameRate));
			}
		}
		return list.AsReadOnly();
	}

	public static string LocalizeTextForFrameSetting(FrameSetting frameSetting)
	{
		if (frameSetting.VsyncCount == 0 && frameSetting.FrameRate == -1)
		{
			return "Setting.NoLimit".Localize();
		}
		if (frameSetting.IsVsync)
		{
			return "Setting.Vsync".LocalizeFormat(frameSetting.FrameRate);
		}
		return "Setting.NonVsync".LocalizeFormat(frameSetting.FrameRate);
	}
}
