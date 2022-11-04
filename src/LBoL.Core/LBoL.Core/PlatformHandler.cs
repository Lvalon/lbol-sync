namespace LBoL.Core;

public abstract class PlatformHandler
{
	public abstract bool Init();

	public abstract void Update();

	public abstract void Shutdown();

	public abstract Locale GetDefaultLocale();

	public abstract string GetSaveDataFolder();

	public abstract void SetMainMenuInfo(MainMenuStatus status);

	public abstract void SetGameRunInfo(GameRunController gameRun);

	public abstract bool TryGetAchievement(string id, out bool result);

	public abstract void SetAchievement(string id);

	public abstract void ClearAchievement(string id);
}
