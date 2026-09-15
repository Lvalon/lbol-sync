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

	private bool _userStatsReceived;

	private bool _isSteamDeck;

	private Callback<GamepadTextInputDismissed_t> _gamepadTextInputDismissed;

	private Action<string> _onGamepadTextInputDismissed;

	public override bool IsSteamDeck => _isSteamDeck;

	public override GamepadInputStyle PreferredGamepadInputStyle
	{
		get
		{
			if (!IsSteamDeck)
			{
				return GamepadInputStyle.Xbox;
			}
			return GamepadInputStyle.SteamDeck;
		}
	}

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
		_isSteamDeck = IsRunningOnSteamDeck();
		_gamepadTextInputDismissed = Callback<GamepadTextInputDismissed_t>.Create(OnGamepadTextInputDismissed);
		Callback<UserStatsReceived_t>.Create(OnUserStatsReceived);
		SteamUserStats.RequestCurrentStats();
		return true;
	}

	private static bool IsRunningOnSteamDeck()
	{
		try
		{
			return SteamUtils.IsSteamRunningOnSteamDeck();
		}
		catch (Exception ex)
		{
			Debug.LogWarning("[Steam] Steam Deck detection failed, using Xbox input prompts. " + ex.Message);
			return false;
		}
	}

	public override bool TryShowGamepadTextInput(string description, string existingText, int characterLimit, Action<string> onDismissed)
	{
		if (!IsSteamDeck || _onGamepadTextInputDismissed != null || onDismissed == null)
		{
			return false;
		}
		_onGamepadTextInputDismissed = onDismissed;
		if (SteamUtils.ShowGamepadTextInput(EGamepadTextInputMode.k_EGamepadTextInputModeNormal, EGamepadTextInputLineMode.k_EGamepadTextInputLineModeSingleLine, description ?? "", (characterLimit > 0) ? ((uint)characterLimit) : 50u, existingText ?? ""))
		{
			return true;
		}
		_onGamepadTextInputDismissed = null;
		Debug.LogWarning("[Steam] Could not open the Steam Deck keyboard.");
		return false;
	}

	private void OnGamepadTextInputDismissed(GamepadTextInputDismissed_t param)
	{
		if (_onGamepadTextInputDismissed == null || param.m_unAppID != AppId)
		{
			return;
		}
		Action<string> onGamepadTextInputDismissed = _onGamepadTextInputDismissed;
		_onGamepadTextInputDismissed = null;
		string pchText = null;
		if (param.m_bSubmitted)
		{
			uint enteredGamepadTextLength = SteamUtils.GetEnteredGamepadTextLength();
			if (enteredGamepadTextLength == 0)
			{
				pchText = "";
			}
			else if (!SteamUtils.GetEnteredGamepadTextInput(out pchText, enteredGamepadTextLength))
			{
				Debug.LogWarning("[Steam] Could not read the Steam Deck keyboard input.");
			}
		}
		onGamepadTextInputDismissed(pchText);
	}

	private void OnUserStatsReceived(UserStatsReceived_t param)
	{
		if (AppId.m_AppId != param.m_nGameID)
		{
			Debug.LogError("");
		}
		else if (param.m_eResult != EResult.k_EResultOK)
		{
			Debug.LogError($"Request user stats failed: {param.m_eResult}");
		}
		else
		{
			_userStatsReceived = true;
		}
	}

	public override void Update()
	{
		SteamAPI.RunCallbacks();
	}

	public override void Shutdown()
	{
		_gamepadTextInputDismissed?.Dispose();
		_gamepadTextInputDismissed = null;
		_onGamepadTextInputDismissed = null;
		SteamAPI.Shutdown();
	}

	public override Locale GetDefaultLocale()
	{
		return SteamUtils.GetSteamUILanguage() switch
		{
			"schinese" => Locale.ZhHans, 
			"tchinses" => Locale.ZhHant, 
			"english" => Locale.En, 
			"russian" => Locale.Ru, 
			"japanese" => Locale.Ja, 
			"polish" => Locale.Pl, 
			"portuguese" => Locale.Pt, 
			"brazilian" => Locale.Pt, 
			"spanish" => Locale.Es, 
			"french" => Locale.Fr, 
			"turkish" => Locale.Tr, 
			"koreana" => Locale.Ko, 
			"vietnamese" => Locale.Vi, 
			"italian" => Locale.It, 
			"german" => Locale.De, 
			"ukrainian" => Locale.Uk, 
			"hungarian" => Locale.Hu, 
			_ => Locale.En, 
		};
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

	public override void SetGameRunInfo(GameRunController gameRun, bool modding)
	{
		if (modding && !gameRun.Player.IsSteamRichPresenceCharacter)
		{
			SteamFriends.SetRichPresence("steam_display", "#StatusMod");
			return;
		}
		SteamFriends.SetRichPresence("player", gameRun.Player.Id);
		SteamFriends.SetRichPresence("stage", gameRun.CurrentStage.IsNormalStage ? gameRun.CurrentStage.Id : "Unknown");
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

	public override void SetAchievement(string key)
	{
		if (!_userStatsReceived)
		{
			Debug.LogError("[Steam] Cannot set achievement before user stats received");
		}
		else if (!SteamUserStats.SetAchievement(key))
		{
			Debug.LogError("[Steam] Cannot set achievement " + key);
		}
		else if (!SteamUserStats.StoreStats())
		{
			Debug.LogError("[Steam] Failed to store stats");
		}
	}

	public override void ClearAchievement(string key)
	{
		if (!_userStatsReceived)
		{
			Debug.LogError("[Steam] Cannot clear achievement before user stats received");
		}
		else if (!SteamUserStats.ClearAchievement(key))
		{
			Debug.LogError("[Steam] Cannot clear achievement " + key);
		}
		else if (!SteamUserStats.StoreStats())
		{
			Debug.LogError("[Steam] Failed to store stats");
		}
	}
}
