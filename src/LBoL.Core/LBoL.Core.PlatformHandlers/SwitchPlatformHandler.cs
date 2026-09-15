namespace LBoL.Core.PlatformHandlers;

public sealed class SwitchPlatformHandler : PlatformHandler
{
	public override GamepadInputStyle PreferredGamepadInputStyle => GamepadInputStyle.Switch;

	public override bool Init()
	{
		return true;
	}

	public override void Update()
	{
	}

	public override void Shutdown()
	{
	}

	public override Locale GetDefaultLocale()
	{
		return Locale.En;
	}

	public override string GetSaveDataFolder()
	{
		return "MySave:/";
	}

	public override void SetMainMenuInfo(MainMenuStatus status)
	{
	}

	public override void SetGameRunInfo(GameRunController gameRun, bool modding)
	{
	}

	public override void SetAchievement(string key)
	{
	}

	public override void ClearAchievement(string key)
	{
	}
}
