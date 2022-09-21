using System;
using System.IO;
using System.Text;
using AOT;
using Steamworks;
using UnityEngine;

namespace LBoL.Core.PlatformHandlers;

public sealed class SteamPlatformHandler : PlatformHandler
{
	private static readonly AppId_t AppId = (AppId_t)1140150u;

	private ulong _steamId;

	[MonoPInvokeCallback(typeof(SteamAPIWarningMessageHook_t))]
	private static void SteamAPIDebugTextHook(int nSeverity, StringBuilder pchDebugText)
	{
		Debug.LogWarning(pchDebugText);
	}

	public override bool Init()
	{
		if (!Packsize.Test())
		{
			Debug.LogError("[Steamworks.NET] Packsize Test returned false, the wrong version of Steamworks.NET is being run in this platform.");
		}
		if (!DllCheck.Test())
		{
			Debug.LogError("[Steamworks.NET] DllCheck Test returned false, One or more of the Steamworks binaries seems to be the wrong version.");
		}
		try
		{
			if (SteamAPI.RestartAppIfNecessary(AppId))
			{
				return false;
			}
		}
		catch (DllNotFoundException)
		{
			Debug.LogError("[Steamworks.NET] Could not load [lib]steam_api.dll/so/dylib. It's likely not in the correct location. Refer to the README for more details.");
			return false;
		}
		if (!SteamAPI.Init())
		{
			Debug.LogError("[Steamworks.NET] SteamAPI_Init() failed. Refer to Valve's documentation or the comment above this line for more information.");
			return false;
		}
		SteamClient.SetWarningMessageHook(SteamAPIDebugTextHook);
		_steamId = SteamUser.GetSteamID().m_SteamID;
		return true;
	}

	public override void Update()
	{
		SteamAPI.RunCallbacks();
	}

	public override void Shutdown()
	{
		SteamAPI.Shutdown();
	}

	public override Locale GetDefaultLocale()
	{
		return SteamApps.GetCurrentGameLanguage() switch
		{
			"schinese" => Locale.ZhHans, 
			"english" => Locale.En, 
			"russian" => Locale.Ru, 
			_ => Locale.En, 
		};
	}

	public override string GetUserName()
	{
		return SteamFriends.GetPersonaName();
	}

	public override string GetLocalSettingsFolder()
	{
		return Path.Combine(Application.persistentDataPath);
	}

	public override string GetRoamingSettingsFolder()
	{
		return Path.Combine(Application.persistentDataPath, _steamId.ToString());
	}

	public override string GetSaveDataFolder()
	{
		return Path.Combine(Application.persistentDataPath, _steamId.ToString());
	}

	public override void SetMainMenuInfo(MainMenuStatus status)
	{
		SteamFriends.SetRichPresence("status", status.ToString());
		SteamFriends.SetRichPresence("steam_display", "#StatusMainMenu");
	}

	public override void SetGameRunInfo(GameRunController gameRun)
	{
		SteamFriends.SetRichPresence("player", gameRun.Player.Id);
		SteamFriends.SetRichPresence("stage", gameRun.CurrentStage.Id);
		SteamFriends.SetRichPresence("level", gameRun.CurrentStation.Level.ToString());
		string text = gameRun.Difficulty.ToString();
		int puzzleLevel = PuzzleFlags.GetPuzzleLevel(gameRun.Puzzles);
		if (puzzleLevel > 0)
		{
			text += $"({puzzleLevel})";
		}
		SteamFriends.SetRichPresence("difficulty", text);
		SteamFriends.SetRichPresence("steam_display", "#StatusGameRun");
	}
}
