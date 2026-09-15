using UnityEngine;

namespace LBoL.Presentation;

public static class PlatformPresentationSettings
{
	public static bool isPreviewSwitchInEditorPlayMode { get; set; }

	public static bool isActualSwitchRuntime => false;

	public static bool isSwitchLayout
	{
		get
		{
			if (Application.isPlaying)
			{
				return isPreviewSwitchInEditorPlayMode;
			}
			return false;
		}
	}

	public static bool isLowResolution
	{
		get
		{
			if (isSwitchLayout)
			{
				return true;
			}
			if (!Application.isPlaying)
			{
				return false;
			}
			PlatformHandlerRunner instance = PlatformHandlerRunner.Instance;
			if (instance != null)
			{
				return instance.PlatformHandler?.IsSteamDeck ?? false;
			}
			return false;
		}
	}

	public static bool IsPreviewSwitchInEditorPlayMode
	{
		get
		{
			return isPreviewSwitchInEditorPlayMode;
		}
		set
		{
			isPreviewSwitchInEditorPlayMode = value;
		}
	}

	public static bool IsSwitchLayout => isSwitchLayout;

	public static bool IsLowResolution => isLowResolution;
}
