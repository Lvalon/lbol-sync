namespace LBoL.Core;

public abstract class PlatformHandler
{
	public abstract bool Init();

	public abstract void Update();

	public abstract void Shutdown();

	public abstract Locale GetDefaultLocale();

	public abstract string GetUserName();

	public abstract string GetLocalSettingsFolder();

	public abstract string GetRoamingSettingsFolder();

	public abstract string GetSaveDataFolder();

	public abstract void SetMainMenuInfo(MainMenuStatus status);

	public abstract void SetGameRunInfo(GameRunController gameRun);
}
