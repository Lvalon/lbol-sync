using System;

namespace LBoL.Core;

public abstract class PlatformHandler
{
	public virtual GamepadInputStyle PreferredGamepadInputStyle => GamepadInputStyle.Xbox;

	public virtual bool IsSteamDeck => false;

	public abstract bool Init();

	public abstract void Update();

	public abstract void Shutdown();

	public virtual bool TryShowGamepadTextInput(string description, string existingText, int characterLimit, Action<string> onDismissed)
	{
		return false;
	}

	public abstract Locale GetDefaultLocale();

	public abstract string GetSaveDataFolder();

	public abstract void SetMainMenuInfo(MainMenuStatus status);

	public abstract void SetGameRunInfo(GameRunController gameRun, bool modding);

	public abstract void SetAchievement(string key);

	public abstract void ClearAchievement(string key);
}
