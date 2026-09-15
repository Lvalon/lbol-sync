using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Linq;
using Cysharp.Threading.Tasks;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Adventures;
using LBoL.Core.Battle;
using LBoL.Core.Cards;
using LBoL.Core.Dialogs;
using LBoL.Core.SaveData;
using LBoL.Core.Stations;
using LBoL.Core.Stats;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Lore;
using LBoL.EntityLib.Stages.NormalStages;
using LBoL.Presentation.Effect;
using LBoL.Presentation.Environments;
using LBoL.Presentation.I10N;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using LBoL.Presentation.Units;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;
using Yarn;

namespace LBoL.Presentation;

public class GameMaster : Singleton<GameMaster>, IGameRunAchievementHandler, IGameRunVisualTrigger
{
	public sealed class MainMenuInputActionHandler : IInputActionHandler
	{
		public void OnCancel()
		{
			VnPanel panel = UiManager.GetPanel<VnPanel>();
			if (panel.IsRunning)
			{
				if (panel.CanSkipAll)
				{
					UiManager.GetDialog<MessageDialog>().Show(new MessageContent
					{
						TextKey = "SkipDialog",
						Buttons = DialogButtons.ConfirmCancel,
						OnConfirm = panel.SkipAll
					});
				}
				return;
			}
			GameResultPanel panel2 = UiManager.GetPanel<GameResultPanel>();
			if (!panel2.IsVisible || !panel2.OnInputCancel())
			{
				MainMenuPanel panel3 = UiManager.GetPanel<MainMenuPanel>();
				if (panel3.IsEarlyAccessShowing)
				{
					panel3.UI_SwitchEarlyAccessHint(isOn: false);
				}
				else if (panel3.IsMainMenuGroup)
				{
					panel3.UI_QuitGame();
				}
				else
				{
					panel3.UI_ShowMainMenu();
				}
			}
		}

		public void OnRightClickCancel()
		{
			VnPanel panel = UiManager.GetPanel<VnPanel>();
			if (panel.IsRunning)
			{
				if (panel.CanSkipAll)
				{
					UiManager.GetDialog<MessageDialog>().Show(new MessageContent
					{
						TextKey = "SkipDialog",
						Buttons = DialogButtons.ConfirmCancel,
						OnConfirm = panel.SkipAll
					});
				}
			}
			else
			{
				MainMenuPanel panel2 = UiManager.GetPanel<MainMenuPanel>();
				if (panel2.IsEarlyAccessShowing)
				{
					panel2.UI_SwitchEarlyAccessHint(isOn: false);
				}
				else if (!panel2.IsMainMenuGroup)
				{
					panel2.UI_ShowMainMenu();
				}
			}
		}

		public void BeginSkipDialog()
		{
			UiManager.GetPanel<VnPanel>().UserSkipDialog(skip: true);
		}

		public void EndSkipDialog()
		{
			UiManager.GetPanel<VnPanel>().UserSkipDialog(skip: false);
		}
	}

	private sealed class GameRunInputActionHandler : IInputActionHandler
	{
		public void OnNavigate(NavigateDirection dir)
		{
			PlayBoard panel = UiManager.GetPanel<PlayBoard>();
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice != InputDeviceType.MouseAndKeyboard)
			{
				panel.HandleGamepadNavigate(dir);
			}
			else if (!UiManager.GetPanel<VnPanel>().HandleNavigateAction(dir))
			{
				panel.HandleNavigateFromKey(dir);
			}
		}

		public void OnConfirm()
		{
			if (!UiManager.GetPanel<VnPanel>().HandleConfirmAction())
			{
				UiManager.GetPanel<PlayBoard>().HandleConfirmAction();
			}
		}

		public void OnCancel()
		{
			if (!UiManager.GetPanel<VnPanel>().HandleCancelAction())
			{
				GameResultPanel panel = UiManager.GetPanel<GameResultPanel>();
				if ((!panel.IsVisible || !panel.OnInputCancel()) && !UiManager.GetPanel<PlayBoard>().HandleCancelAction() && Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
				{
					UiManager.GetPanel<SettingPanel>().Show(SettingsPanelType.InGame);
				}
			}
		}

		public void OnRightClickCancel()
		{
			if (!UiManager.GetPanel<VnPanel>().HandleCancelAction())
			{
				UiManager.GetPanel<PlayBoard>().HandleCancelAction();
			}
		}

		public void BeginSkipDialog()
		{
			UiManager.GetPanel<VnPanel>().UserSkipDialog(skip: true);
		}

		public void EndSkipDialog()
		{
			UiManager.GetPanel<VnPanel>().UserSkipDialog(skip: false);
		}

		public void BeginShowEnemyMoveOrder()
		{
			GameDirector.SetEnemyMoveOrderVisible(visible: true);
		}

		public void EndShowEnemyMoveOrder()
		{
			GameDirector.SetEnemyMoveOrderVisible(visible: false);
		}

		public void OnSelect(int i)
		{
			if (!UiManager.GetPanel<VnPanel>().HandleSelectionFromKey(i))
			{
				UiManager.GetPanel<PlayBoard>().HandleSelectionFromKey(i);
			}
		}

		public void OnPoolMana(ManaColor color)
		{
			UiManager.GetPanel<PlayBoard>().HandlePoolMana(color);
		}

		public void OnUseUs()
		{
			UiManager.GetPanel<PlayBoard>().HandleUseUsFromKey();
		}

		public void OnEndTurn()
		{
			UiManager.GetPanel<PlayBoard>().HandleEndTurnFromKey();
		}

		public void OnToggleMap()
		{
			UiManager.GetPanel<SystemBoard>().ToggleMapPanel();
		}

		public void OnToggleBaseDeck()
		{
			UiManager.GetPanel<SystemBoard>().ShowBaseDeck();
		}

		public void OnToggleDrawZone()
		{
			UiManager.GetPanel<PlayBoard>().ShowDrawZone();
		}

		public void OnToggleDiscardZone()
		{
			UiManager.GetPanel<PlayBoard>().ShowDiscardZone();
		}

		public void OnToggleExileZone()
		{
			UiManager.GetPanel<PlayBoard>().ShowExileZone();
		}

		public void OnToggleMinimize()
		{
			if (!UiManager.GetPanel<SelectCardPanel>().SwitchMinimized())
			{
				UiManager.GetPanel<SelectBaseManaPanel>().SwitchMinimized();
			}
		}
	}

	public enum GameRunSaveDataLoadResult
	{
		Success,
		NotFound,
		VersionMismatch,
		Failed
	}

	private class GameStatisticData
	{
		public int BluePoint;

		public List<ScoreData> ScoreDatas;

		public float DifficultyMultipler;

		public int DebugExp;
	}

	public enum GameMasterStatus
	{
		GameEntry,
		MainMenu,
		InGame
	}

	public static List<ModInfo> ModInfos;

	public static readonly List<ModInfo> TestMods = new List<ModInfo>
	{
		new ModInfo("PatchouliModA", "1.001"),
		new ModInfo("PatchouliModB", "1.0.0"),
		new ModInfo("PatchouliModC", "1.00c"),
		new ModInfo("PatchouliModD", "1.0"),
		new ModInfo("PatchouliModEEEEEEEEEEEEEEEEEEEEEEEEEEEEEEE", "1.0")
	};

	private const bool SaveCompressed = true;

	private const int MaxHistory = 50;

	private int? _currentSaveIndex;

	[MaybeNull]
	private ProfileSaveData _currentProfileSaveData;

	private DateTime _currentGameRunStartTime;

	private readonly List<string> _storyBossList = new List<string> { "Marisa", "Sakuya", "Cirno", "Koishi", "Long", "Sanae", "Seija" };

	private static readonly List<Type> MainMenuUiList = new List<Type>();

	private static readonly List<Type> GameRunUiList = new List<Type>();

	private static readonly Dictionary<Type, List<IAdventureHandler>> ExtraAdventureHandlers = new Dictionary<Type, List<IAdventureHandler>>();

	private static bool _quitConfirmed;

	private static readonly Vector2 CursorHotpot = new Vector2(4f, 2f);

	private const string UseLbolCursorName = "UseLbolCursor";

	private const string AnimatingEnvironmentName = "IsAnimatingEnvironmentEnabled";

	private static bool _isAnimatingEnvironmentEnabled;

	public const string VsyncCountName = "VsyncCount";

	public const string TargetFrameRateName = "TargetFrameRate";

	private static UnitView PlayerView => Singleton<GameDirector>.Instance.PlayerUnitView;

	public static bool PlayingWithMod => Modding;

	public static bool Modding { get; private set; }

	public static string SysFileName => "sys.sav";

	public int? CurrentSaveIndex => _currentSaveIndex;

	public ProfileSaveData CurrentProfile => _currentProfileSaveData;

	public int CurrentProfileLevel
	{
		get
		{
			if (_currentProfileSaveData == null)
			{
				return 0;
			}
			return ExpHelper.GetLevelForTotalExp(_currentProfileSaveData.Exp);
		}
	}

	public GameRunSaveData GameRunSaveData { get; private set; }

	public static int TurboLevel
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.TurboLevel ?? 1;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			if (gameSettingsSaveData != null)
			{
				int num = Mathf.Clamp(value, 1, 4);
				if (gameSettingsSaveData.TurboLevel != num)
				{
					gameSettingsSaveData.TurboLevel = num;
					gameSettingsSaveData.IsTurboMode = num >= 2;
					SetTurboLevel(num);
					Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
				}
			}
		}
	}

	public static bool ShowVerboseKeywords
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.ShowVerboseKeywords ?? true;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.ShowVerboseKeywords = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool ShowIllustrator
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.ShowIllustrator ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.ShowIllustrator = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool IsLargeTooltips
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.IsLargeTooltips ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.IsLargeTooltips = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool PreferWideTooltips
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.PreferWideTooltips ?? L10nManager.Info.PreferWideTooltip;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.PreferWideTooltips = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool RightClickCancel
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.RightClickCancel ?? true;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.RightClickCancel = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool IsLoopOrder
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.IsLoopOrder ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.IsLoopOrder = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool SingleEnemyAutoSelect
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.SingleEnemyAutoSelect ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.SingleEnemyAutoSelect = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static QuickPlayLevel QuickPlayLevel
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.QuickPlayLevel ?? QuickPlayLevel.Default;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.QuickPlayLevel = value;
			Singleton<GameMaster>.Instance.SaveProfile();
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool ShowXCostEmptyUseWarning
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.ShowXCostEmptyUseWarning ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.ShowXCostEmptyUseWarning = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool ShowShortcut
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.ShowShortcut ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.ShowShortcut = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool ShowCardOrder
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.ShowCardOrder ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.ShowCardOrder = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool ShowReload
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.ShowReload ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.ShowReload = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool Shake
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.Shake ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.Shake = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool CostMoreLeft
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.CostMoreLeft ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.CostMoreLeft = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static HintLevel HintLevel
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.HintLevel ?? HintLevel.Detailed;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.HintLevel = value;
			Singleton<GameMaster>.Instance.SaveProfile();
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static bool DefaultShowRandomResult
	{
		get
		{
			return Singleton<GameMaster>.Instance.TryGetGameSettings()?.ShowRandomResult ?? false;
		}
		set
		{
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
			gameSettingsSaveData.ShowRandomResult = value;
			Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		}
	}

	public static int SwitchResolutionMode
	{
		get
		{
			return (Singleton<GameMaster>.Instance._currentProfileSaveData?.Settings)?.SwitchResolutionMode ?? CameraController.SwitchResolutionMode;
		}
		set
		{
			CameraController.SwitchResolutionMode = value;
			GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance._currentProfileSaveData?.Settings;
			if (gameSettingsSaveData != null)
			{
				gameSettingsSaveData.SwitchResolutionMode = value;
				Singleton<GameMaster>.Instance.SaveProfile();
			}
		}
	}

	public static bool ShowDetailedHint => HintLevel == HintLevel.Detailed;

	public static bool ShowBriefHint
	{
		get
		{
			HintLevel hintLevel = HintLevel;
			return hintLevel == HintLevel.Detailed || hintLevel == HintLevel.Brief;
		}
	}

	public static bool EnableKeyboard => true;

	public GameRunController CurrentGameRun { get; private set; }

	public static bool ShowPoseAnimation { get; set; }

	public int CurrentGameRunPlayedSeconds
	{
		get
		{
			if (CurrentGameRun == null)
			{
				throw new InvalidOperationException("Cannot query played-seconds while CurrentGameRun is null");
			}
			return (DateTime.Now - _currentGameRunStartTime).TotalSeconds.CeilingToInt() + CurrentGameRun.PlayedSeconds;
		}
	}

	public static bool ShowRandomResult
	{
		get
		{
			if (Singleton<GameMaster>.Instance.CurrentGameRun != null)
			{
				return Singleton<GameMaster>.Instance.CurrentGameRun.ShowRandomResult;
			}
			return false;
		}
	}

	public static PlatformHandler PlatformHandler => PlatformHandlerRunner.Instance.PlatformHandler;

	public static bool ShowCardId { get; set; }

	public static int? TempDebugExp { get; set; }

	public static bool ShowAllCardsInMuseum { get; set; }

	private static Texture2D CursorTexture { get; set; }

	public static bool UseLbolCursor { get; private set; }

	public static bool IsAnimatingEnvironmentEnabled
	{
		get
		{
			return _isAnimatingEnvironmentEnabled;
		}
		set
		{
			if (_isAnimatingEnvironmentEnabled != value)
			{
				_isAnimatingEnvironmentEnabled = value;
				PlayerPrefs.SetInt("IsAnimatingEnvironmentEnabled", value ? 1 : 0);
			}
		}
	}

	public static GameMasterStatus Status { get; set; }

	public static event Action<GameSettingsSaveData> SettingsChanged;

	public static void IncreaseStats(ProfileStatsKey key)
	{
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		if (currentProfile != null)
		{
			if (key != ProfileStatsKey.PayMoney)
			{
				throw new ArgumentOutOfRangeException("key", key, null);
			}
			int num = currentProfile.PayMoneyCount;
			if (num < 5)
			{
				num = (currentProfile.PayMoneyCount = num + 1);
			}
			if (num >= 5)
			{
				UnlockAchievement(AchievementKey.MystiaAdventure);
			}
		}
		else
		{
			Debug.LogError("Cannot increase profile stats while profile is null");
		}
	}

	public static void UnlockAchievement(string key)
	{
		PlatformHandler.SetAchievement(key);
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		if (currentProfile != null)
		{
			if (!currentProfile.Achievements.Contains(key))
			{
				currentProfile.Achievements.Add(key);
				currentProfile.Achievements.Sort();
				Singleton<GameMaster>.Instance.SaveProfile();
				UiManager.GetPanel<TopMessagePanel>().UnlockAchievement(key);
			}
		}
		else
		{
			Debug.LogError("Cannot unlock achievement while profile is null");
		}
	}

	public static void UnlockAchievement(AchievementKey achievementKey)
	{
		UnlockAchievement(achievementKey.ToString());
	}

	public static void ClearAchievement(string key)
	{
		PlatformHandler.ClearAchievement(key);
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		if (currentProfile != null)
		{
			currentProfile.Achievements.Remove(key);
			Singleton<GameMaster>.Instance.SaveProfile();
		}
		else
		{
			Debug.LogError("Cannot clear achievement while profile is null");
		}
	}

	public static void ClearAllAchievements()
	{
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		if (currentProfile != null)
		{
			foreach (string achievement in currentProfile.Achievements)
			{
				PlatformHandler.ClearAchievement(achievement);
			}
			currentProfile.Achievements.Clear();
			Singleton<GameMaster>.Instance.SaveProfile();
		}
		else
		{
			Debug.LogError("Cannot clear achievement while profile is null");
		}
	}

	public static void UnlockAllAchievements()
	{
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		if (currentProfile != null)
		{
			foreach (AchievementConfig item in AchievementConfig.AllConfig())
			{
				string id = item.Id;
				if (!currentProfile.Achievements.Contains(id))
				{
					currentProfile.Achievements.Add(id);
					UiManager.GetPanel<TopMessagePanel>().UnlockAchievement(id);
				}
			}
			currentProfile.Achievements.Sort();
			Singleton<GameMaster>.Instance.SaveProfile();
		}
		else
		{
			Debug.LogError("Cannot unlock achievement while profile is null");
		}
	}

	void IGameRunAchievementHandler.IncreaseStats(ProfileStatsKey statsKey)
	{
		IncreaseStats(statsKey);
	}

	void IGameRunAchievementHandler.UnlockAchievement(AchievementKey achievementKey)
	{
		UnlockAchievement(achievementKey);
	}

	public void OnGainMaxHp(int deltaMaxHp, bool triggerVisual)
	{
		UiManager.GetPanel<SystemBoard>().OnMaxHpChanged();
		GameDirector.Player.OnMaxHpChanged();
	}

	public void OnLoseMaxHp(int deltaMaxHp, bool triggerVisual)
	{
		UiManager.GetPanel<SystemBoard>().OnMaxHpChanged();
		GameDirector.Player.OnMaxHpChanged();
	}

	public void OnSetHpAndMaxHp(int hp, int maxHp, bool triggerVisual)
	{
		UiManager.GetPanel<SystemBoard>().OnMaxHpChanged();
		GameDirector.Player.OnMaxHpChanged();
	}

	public void OnEnemySetHpAndMaxHp(int index, int hp, int maxHp, bool triggerVisual)
	{
		GameDirector.GetEnemyByRootIndex(index).OnMaxHpChanged();
	}

	public void OnDamage(DamageInfo damage, bool triggerVisual)
	{
		UiManager.GetPanel<SystemBoard>().OnHpChanged();
		GameDirector.Player.OnDamageReceived(damage);
	}

	public void OnHeal(int amount, bool triggerVisual, string audioName)
	{
		if (triggerVisual)
		{
			bool flag = amount > 12;
			EffectManager.CreateEffect(flag ? "UnitHealLarge" : "UnitHeal", PlayerView.EffectRoot, local: true);
			if (audioName.IsNullOrEmpty())
			{
				AudioManager.PlayUi(flag ? "HealLarge" : "Heal");
			}
			else
			{
				AudioManager.PlayUi(audioName);
			}
			PopupHud.Instance.HealPopupFromScene(amount, PlayerView.transform.position);
		}
		UiManager.GetPanel<SystemBoard>().OnHpChanged();
		GameDirector.Player.OnHealingReceived(amount);
	}

	public void OnGainMoney(int value, bool triggerVisual, [MaybeNull] VisualSourceData sourceData)
	{
		VisualSourceType? visualSourceType = sourceData?.SourceType;
		bool flag;
		if (visualSourceType.HasValue)
		{
			VisualSourceType valueOrDefault = visualSourceType.GetValueOrDefault();
			if ((uint)(valueOrDefault - 3) <= 1u)
			{
				flag = true;
				goto IL_0037;
			}
		}
		flag = false;
		goto IL_0037;
		IL_0037:
		if (flag)
		{
			UiManager.GetPanel<SystemBoard>().CreateMoneyGainVisual(CameraController.ScenePositionToWorldPositionInUI(Vector3.zero), value, UiManager.GetPanel<GameRunVisualPanel>().transform);
		}
		visualSourceType = sourceData?.SourceType;
		if (visualSourceType.HasValue && visualSourceType == VisualSourceType.Entity)
		{
			Vector3? vector = UiManager.GetPanel<PlayBoard>().FindActionSourceWorldPosition(sourceData.Source);
			if (vector.HasValue)
			{
				Vector3 valueOrDefault2 = vector.GetValueOrDefault();
				UiManager.GetPanel<SystemBoard>().CreateMoneyGainVisual(valueOrDefault2, value, UiManager.GetPanel<GameRunVisualPanel>().transform);
			}
			else
			{
				UiManager.GetPanel<SystemBoard>().CreateMoneyGainVisual(CameraController.ScenePositionToWorldPositionInUI(Vector3.zero), value, UiManager.GetPanel<GameRunVisualPanel>().transform);
			}
		}
		visualSourceType = sourceData?.SourceType;
		if (visualSourceType.HasValue && visualSourceType == VisualSourceType.AbandonReward)
		{
			UiManager.GetPanel<SystemBoard>().CreateMoneyGainVisual(UiManager.GetPanel<RewardPanel>().AbandonPos, value, UiManager.GetPanel<GameRunVisualPanel>().transform);
		}
		UiManager.GetPanel<SystemBoard>().OnMoneyChanged();
	}

	public void OnConsumeMoney(int value)
	{
		UiManager.GetPanel<SystemBoard>().OnMoneyChanged();
	}

	public void OnLoseMoney(int value)
	{
		UiManager.GetPanel<SystemBoard>().OnMoneyChanged();
	}

	public void OnGainPower(int value, bool triggerVisual)
	{
		UiManager.GetPanel<UltimateSkillPanel>().GainPower(value);
	}

	public void OnConsumePower(int value, bool triggerVisual)
	{
		UiManager.GetPanel<UltimateSkillPanel>().ConsumePower(value);
	}

	public void OnLosePower(int value, bool triggerVisual)
	{
		UiManager.GetPanel<UltimateSkillPanel>().LosePower(value);
	}

	public void OnAddDeckCards(Card[] cards, bool triggerVisual, [MaybeNull] VisualSourceData sourceData)
	{
		UiManager.GetPanel<SystemBoard>().OnDeckChanged();
		if (sourceData != null)
		{
			if (sourceData.SourceType == VisualSourceType.Reward)
			{
				UiManager.GetPanel<GameRunVisualPanel>().PlayAddToDeckEffect(cards, new CardWidget[1] { UiManager.GetPanel<RewardPanel>().ExtractBufferedCard() });
			}
			else if (sourceData.SourceType == VisualSourceType.Shop)
			{
				UiManager.GetPanel<GameRunVisualPanel>().PlayAddToDeckEffect(cards, new CardWidget[1] { UiManager.GetPanel<ShopPanel>().ExtractBufferedCard() });
			}
			else if (sourceData.SourceType == VisualSourceType.CardSelect)
			{
				UiManager.GetPanel<GameRunVisualPanel>().PlayAddToDeckEffect(cards, new CardWidget[1] { UiManager.GetPanel<SelectCardPanel>().ExtractBufferedCard() });
			}
			else
			{
				UiManager.GetPanel<GameRunVisualPanel>().PlayAddToDeckEffect(cards, null, 0.5f + 0.2f * (float)cards.Length);
			}
		}
		else
		{
			UiManager.GetPanel<GameRunVisualPanel>().PlayAddToDeckEffect(cards, null, 0.5f + 0.2f * (float)cards.Length);
		}
	}

	public void OnRemoveDeckCards(Card[] cards, bool triggerVisual)
	{
		UiManager.GetPanel<SystemBoard>().OnDeckChanged();
		ShowCardsPanel panel = UiManager.GetPanel<ShowCardsPanel>();
		if (panel.IsVisible)
		{
			panel.RemoveCardsIfContains(cards);
		}
		if (triggerVisual)
		{
			UiManager.GetPanel<GameRunVisualPanel>().ViewRemoveDeckCards(cards);
		}
	}

	public void OnUpgradeDeckCards(Card[] cards, bool triggerVisual)
	{
		UiManager.GetPanel<GameRunVisualPanel>().PlayUpgradeDeckCardsEffect(cards, 1f + (float)cards.Length * 0.3f);
	}

	public IEnumerator OnGainExhibit(Exhibit exhibit, bool triggerVisual, [MaybeNull] VisualSourceData sourceData)
	{
		SystemBoard panel = UiManager.GetPanel<SystemBoard>();
		if (triggerVisual && sourceData != null)
		{
			panel.CreateExhibitGainVisual(exhibit, sourceData.SourceType switch
			{
				VisualSourceType.Shop => UiManager.GetPanel<ShopPanel>().GetExhibitPosition(sourceData.Index), 
				VisualSourceType.BossReward => UiManager.GetPanel<BossExhibitPanel>().GetRewardWorldPosition(sourceData.Index), 
				VisualSourceType.Reward => UiManager.GetPanel<RewardPanel>().OnGainExhibitReward(exhibit), 
				VisualSourceType.Vn => UiManager.GetPanel<VnPanel>().GetOptionWorldPosition(sourceData.Index), 
				VisualSourceType.Gap => UiManager.GetPanel<GapOptionsPanel>().GetOptionPosition(sourceData.Index), 
				VisualSourceType.Debug => CameraController.ScenePositionToWorldPositionInUI(Vector3.zero), 
				_ => throw new ArgumentOutOfRangeException(), 
			}, 0.6f);
			panel.OnExhibitAdded(exhibit, 0.6f);
			if (ShowBriefHint && ShouldShowHint("Exhibit"))
			{
				MarkHintAsShown("Exhibit");
				yield return UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
				{
					HintKey = "Exhibit",
					Target = panel.GetRectForHint(),
					Delay = 0.8f
				});
			}
		}
		else
		{
			panel.OnExhibitAdded(exhibit, 0f);
		}
	}

	public void OnLoseExhibit(Exhibit exhibit, bool triggerVisual)
	{
		UiManager.GetPanel<SystemBoard>().OnExhibitRemoved(exhibit);
	}

	public void OnSetBaseMana(ManaGroup mana, bool triggerVisual)
	{
	}

	public void OnGainBaseMana(ManaGroup mana, bool triggerVisual)
	{
	}

	public void OnLoseBaseMana(ManaGroup mana, bool triggerVisual)
	{
	}

	public void CustomVisual(string visualName, bool triggerVisual)
	{
	}

	public static void SetModInfos(IEnumerable<ModInfo> modInfos)
	{
		if (modInfos != null)
		{
			ModInfos = modInfos.ToList();
			Modding = ModInfos.Any();
		}
		else
		{
			Modding = false;
		}
	}

	private static string GetProfileFileName(int index)
	{
		return $"save{index}.sav";
	}

	private static string GetGameRunFileName(int index)
	{
		return $"game{index}.sav";
	}

	private static string GetHistoryFileName(int index)
	{
		return $"history{index}.sav";
	}

	public static void DebugAddExp(int exp)
	{
		ProfileSaveData currentProfileSaveData = Singleton<GameMaster>.Instance._currentProfileSaveData;
		if (currentProfileSaveData == null)
		{
			Debug.LogError("No profile data");
			return;
		}
		currentProfileSaveData.Exp += Math.Min(currentProfileSaveData.Exp + exp, ExpHelper.MaxExp);
		currentProfileSaveData.BluePoint += exp;
		Singleton<GameMaster>.Instance.SaveProfile();
	}

	public static void SaveSys()
	{
		SysSaveData data = new SysSaveData
		{
			SaveIndex = Singleton<GameMaster>.Instance._currentSaveIndex,
			Locale = Localization.CurrentLocale.ToString()
		};
		WriteSaveData(SysFileName, SaveDataHelper.SerializeSys(data, compress: true));
	}

	public static ProfileSaveData CreateAndSelectProfile(int index, string name)
	{
		ProfileSaveData profileSaveData = new ProfileSaveData
		{
			Name = name,
			CreationTimestamp = Utils.ToIso8601Timestamp(DateTime.UtcNow),
			GameVersion = VersionInfo.Current.Version,
			GameRevision = VersionInfo.Current.Revision,
			Settings = 
			{
				IsLargeTooltips = (Screen.height < 1080),
				PreferWideTooltips = L10nManager.Info.PreferWideTooltip
			}
		};
		TryDeleteSaveData(GetGameRunFileName(index), backup: false);
		TryDeleteSaveData(GetHistoryFileName(index), backup: false);
		WriteSaveData(GetProfileFileName(index), SaveDataHelper.SerializeProfile(profileSaveData, compress: true));
		SelectProfile(index);
		try
		{
			UiManager.GetPanel<MuseumPanel>().Initialization();
		}
		catch (Exception)
		{
		}
		return profileSaveData;
	}

	public static ProfileSaveData SetProfileName(int index, string name)
	{
		ProfileSaveData saveData;
		if (index == Singleton<GameMaster>.Instance._currentSaveIndex)
		{
			Singleton<GameMaster>.Instance._currentProfileSaveData.Name = name;
			WriteSaveData(GetProfileFileName(index), SaveDataHelper.SerializeProfile(Singleton<GameMaster>.Instance._currentProfileSaveData, compress: true));
		}
		else if (TryLoadProfileSaveData(index, out saveData))
		{
			if (saveData != null)
			{
				saveData.Name = name;
				WriteSaveData(GetProfileFileName(index), SaveDataHelper.SerializeProfile(saveData, compress: true));
				return saveData;
			}
			Debug.LogWarning($"SelectProfile({index}): profile not found");
		}
		return null;
	}

	public static void SelectProfile(int? index)
	{
		if (index.HasValue)
		{
			int valueOrDefault = index.GetValueOrDefault();
			if (TryLoadProfileSaveData(valueOrDefault, out var saveData))
			{
				if (saveData != null)
				{
					Singleton<GameMaster>.Instance._currentSaveIndex = index;
					Singleton<GameMaster>.Instance._currentProfileSaveData = saveData;
					GameRunSaveData saveData2;
					switch (TryLoadGameRunSaveData(valueOrDefault, out saveData2))
					{
					case GameRunSaveDataLoadResult.Success:
						Singleton<GameMaster>.Instance.GameRunSaveData = saveData2;
						break;
					case GameRunSaveDataLoadResult.NotFound:
						Singleton<GameMaster>.Instance.GameRunSaveData = null;
						break;
					case GameRunSaveDataLoadResult.VersionMismatch:
						Singleton<GameMaster>.Instance.GameRunSaveData = null;
						TryDeleteSaveData(GetGameRunFileName(valueOrDefault), backup: true);
						saveData.HasClearBonus = true;
						Singleton<GameMaster>.Instance.SaveProfile();
						ShowWarningDialogWithKey("GameRunSaveDiscarded", "GameRunSaveDiscardedSubText");
						break;
					case GameRunSaveDataLoadResult.Failed:
						Singleton<GameMaster>.Instance.GameRunSaveData = null;
						TryDeleteSaveData(GetGameRunFileName(valueOrDefault), backup: true);
						ShowErrorDialogWithKey("CorruptedGameRunSaveData");
						break;
					}
					CharacterStatsSaveData[] characterStats = saveData.CharacterStats;
					foreach (CharacterStatsSaveData characterStatsSaveData in characterStats)
					{
						if (characterStatsSaveData.HighestPerfectSuccessDifficulty == GameDifficulty.Lunatic)
						{
							UnlockAchievement("Normal" + characterStatsSaveData.CharacterId);
							UnlockAchievement("True" + characterStatsSaveData.CharacterId);
							UnlockAchievement("Lunatic" + characterStatsSaveData.CharacterId);
						}
						else if (characterStatsSaveData.HighestPerfectSuccessDifficulty.HasValue)
						{
							UnlockAchievement("Normal" + characterStatsSaveData.CharacterId);
							UnlockAchievement("True" + characterStatsSaveData.CharacterId);
						}
						else if (characterStatsSaveData.HighestSuccessDifficulty.HasValue)
						{
							UnlockAchievement("Normal" + characterStatsSaveData.CharacterId);
						}
					}
				}
				else
				{
					Debug.LogWarning($"SelectProfile({index}): profile not found");
					Singleton<GameMaster>.Instance._currentSaveIndex = null;
					Singleton<GameMaster>.Instance._currentProfileSaveData = null;
				}
			}
		}
		else
		{
			Singleton<GameMaster>.Instance._currentSaveIndex = null;
			Singleton<GameMaster>.Instance._currentProfileSaveData = null;
		}
		SaveSys();
		UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
		ProfileSaveData currentProfileSaveData = Singleton<GameMaster>.Instance._currentProfileSaveData;
		if (currentProfileSaveData != null)
		{
			SetTurboLevel(currentProfileSaveData.Settings.TurboLevel);
			currentProfileSaveData.Settings.GamepadButtonBindings = GamepadFaceButtonBindings.ToSaveData(GamepadFaceButtonBindings.Normalize(currentProfileSaveData.Settings.GamepadButtonBindings));
			UiManager.LoadKeyboardBindings(currentProfileSaveData.Settings.KeyboardBindings);
			UiManager.LoadGamepadButtonBindings(currentProfileSaveData.Settings.GamepadButtonBindings);
			GamepadInputFormatter.RefreshAllLoadedTexts();
			int switchResolutionMode = CameraController.SwitchResolutionMode;
			if (currentProfileSaveData.Settings.SwitchResolutionMode == 0 && switchResolutionMode != 0)
			{
				currentProfileSaveData.Settings.SwitchResolutionMode = switchResolutionMode;
			}
			else
			{
				CameraController.SwitchResolutionMode = currentProfileSaveData.Settings.SwitchResolutionMode;
			}
		}
		else
		{
			SetTurboLevel(1);
		}
	}

	public static void DeleteProfile(int index)
	{
		DeleteSaveData(GetProfileFileName(index));
		TryDeleteSaveData(GetGameRunFileName(index), backup: false);
		TryDeleteSaveData(GetHistoryFileName(index), backup: false);
		if (index == Singleton<GameMaster>.Instance._currentSaveIndex)
		{
			Singleton<GameMaster>.Instance._currentProfileSaveData = null;
			Singleton<GameMaster>.Instance._currentSaveIndex = null;
			Singleton<GameMaster>.Instance.GameRunSaveData = null;
		}
		UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
		SaveSys();
	}

	private static void WriteSaveData(string filename, byte[] data)
	{
		try
		{
			string saveDataFolder = PlatformHandler.GetSaveDataFolder();
			if (!Directory.Exists(saveDataFolder))
			{
				Directory.CreateDirectory(saveDataFolder);
			}
			File.WriteAllBytes(Path.Combine(saveDataFolder, filename), data);
		}
		catch (Exception exception)
		{
			Debug.LogError("Failed to save " + filename);
			Debug.LogException(exception);
		}
	}

	private static void DeleteSaveData(string filename)
	{
		try
		{
			File.Delete(Path.Combine(PlatformHandler.GetSaveDataFolder(), filename));
		}
		catch (Exception exception)
		{
			Debug.LogError("Failed to save " + filename);
			Debug.LogException(exception);
		}
	}

	private static bool TryDeleteSaveData(string filename, bool backup)
	{
		try
		{
			string text = Path.Combine(PlatformHandler.GetSaveDataFolder(), filename);
			if (File.Exists(text))
			{
				if (backup)
				{
					File.Copy(text, text + "_backup", overwrite: true);
				}
				File.Delete(text);
				return true;
			}
			return false;
		}
		catch (Exception)
		{
			return false;
		}
	}

	private void AppendGameRunHistory(GameRunRecordSaveData record, int bluePoint)
	{
		int? currentSaveIndex = CurrentSaveIndex;
		if (currentSaveIndex.HasValue)
		{
			int valueOrDefault = currentSaveIndex.GetValueOrDefault();
			string path = Path.Combine(PlatformHandler.GetSaveDataFolder(), GetHistoryFileName(valueOrDefault));
			List<GameRunRecordSaveData> list;
			try
			{
				list = (File.Exists(path) ? SaveDataHelper.DeserializeGameRunHistory(File.ReadAllBytes(path)) : new List<GameRunRecordSaveData>());
			}
			catch (Exception exception)
			{
				Debug.LogError("[GameMaster] Failed to load game-run history");
				Debug.LogException(exception);
				list = new List<GameRunRecordSaveData>();
			}
			record.SaveTimestamp = Utils.ToIso8601Timestamp(DateTime.Now);
			record.BluePoint = bluePoint;
			list.Add(record);
			if (list.Count > 50)
			{
				list.RemoveRange(0, list.Count - 50);
			}
			try
			{
				File.WriteAllBytes(path, SaveDataHelper.SerializeGameRunHistory(list, compress: true));
				return;
			}
			catch (Exception exception2)
			{
				Debug.LogError("[GameMaster] Failed to save game-run history");
				Debug.LogException(exception2);
				return;
			}
		}
		Debug.LogError("[GameMaster] Cannot save game-run history while profile not selected.");
	}

	private void SaveProfile()
	{
		if (!CurrentSaveIndex.HasValue)
		{
			Debug.LogError("SaveIndex is not set, profile not saved");
			return;
		}
		ProfileSaveData currentProfileSaveData = _currentProfileSaveData;
		if (currentProfileSaveData == null)
		{
			Debug.LogError("CurrentProfileSaveData is null, profile not saved");
			return;
		}
		string saveTimestamp = Utils.ToIso8601Timestamp(DateTime.UtcNow);
		currentProfileSaveData.SaveTimestamp = saveTimestamp;
		currentProfileSaveData.GameVersion = VersionInfo.Current.Version;
		currentProfileSaveData.GameRevision = VersionInfo.Current.Revision;
		WriteSaveData(GetProfileFileName(CurrentSaveIndex.Value), SaveDataHelper.SerializeProfile(currentProfileSaveData, compress: true));
	}

	private void SaveProfileWithEndingGameRun(GameRunController gameRun, int bluePoint, GameRunRecordSaveData gameRunRecord)
	{
		if (!CurrentSaveIndex.HasValue)
		{
			Debug.LogError("SaveIndex is not set, profile not saved");
			return;
		}
		ProfileSaveData currentProfileSaveData = _currentProfileSaveData;
		if (currentProfileSaveData == null)
		{
			Debug.LogError("CurrentProfileSaveData is null, profile not saved");
			return;
		}
		if (gameRun.Status == GameRunStatus.Running)
		{
			Debug.LogError("Cannot save profile with running game-run");
			return;
		}
		string characterId = gameRun.Player.Id;
		CharacterStatsSaveData characterStatsSaveData = currentProfileSaveData.CharacterStats.FirstOrDefault((CharacterStatsSaveData s) => s.CharacterId == characterId);
		if (characterStatsSaveData == null)
		{
			characterStatsSaveData = new CharacterStatsSaveData
			{
				CharacterId = characterId
			};
			currentProfileSaveData.CharacterStats = (from s in currentProfileSaveData.CharacterStats.Concat(new CharacterStatsSaveData[1] { characterStatsSaveData })
				orderby s.CharacterId
				select s).ToArray();
		}
		characterStatsSaveData.TotalPlaySeconds += gameRunRecord.TotalSeconds;
		characterStatsSaveData.TotalBluePoint += bluePoint;
		if (gameRun.IsAutoSeed && gameRunRecord.JadeBoxes.Empty())
		{
			if (gameRunRecord.ResultType == GameResultType.Failure)
			{
				characterStatsSaveData.FailCount++;
			}
			else
			{
				GameResultType resultType = gameRunRecord.ResultType;
				if (resultType == GameResultType.NormalEnd || resultType == GameResultType.TrueEndFail)
				{
					characterStatsSaveData.SuccessCount++;
					characterStatsSaveData.PuzzleCount += PuzzleFlags.GetPuzzleLevel(gameRunRecord.Puzzles);
					GameDifficulty? highestSuccessDifficulty = characterStatsSaveData.HighestSuccessDifficulty;
					if (highestSuccessDifficulty.HasValue)
					{
						GameDifficulty valueOrDefault = highestSuccessDifficulty.GetValueOrDefault();
						if (!gameRun.Difficulty.IsHigherThan(valueOrDefault))
						{
							goto IL_0200;
						}
					}
					characterStatsSaveData.HighestSuccessDifficulty = gameRun.Difficulty;
				}
				else if (gameRunRecord.ResultType == GameResultType.TrueEnd)
				{
					characterStatsSaveData.PerfectSuccessCount++;
					characterStatsSaveData.PuzzleCount += PuzzleFlags.GetPuzzleLevel(gameRunRecord.Puzzles);
					GameDifficulty? highestSuccessDifficulty = characterStatsSaveData.HighestPerfectSuccessDifficulty;
					if (highestSuccessDifficulty.HasValue)
					{
						GameDifficulty valueOrDefault2 = highestSuccessDifficulty.GetValueOrDefault();
						if (!gameRun.Difficulty.IsHigherThan(valueOrDefault2))
						{
							goto IL_0200;
						}
					}
					characterStatsSaveData.HighestPerfectSuccessDifficulty = gameRun.Difficulty;
				}
			}
			goto IL_0200;
		}
		goto IL_039b;
		IL_039b:
		if (gameRun.JadeBoxes.NotEmpty() && gameRunRecord.ResultType != GameResultType.Failure)
		{
			UnlockAchievement(AchievementKey.JadeBox);
		}
		currentProfileSaveData.Exp = Math.Min(currentProfileSaveData.Exp + bluePoint, ExpHelper.MaxExp);
		SortedSet<string> sortedSet = new SortedSet<string>(currentProfileSaveData.CardsRevealed);
		foreach (string item in gameRun.Stats.CardsRevealed)
		{
			if (CardConfig.FromId(item) != null)
			{
				sortedSet.Add(item);
			}
		}
		currentProfileSaveData.CardsRevealed = sortedSet.ToList();
		SortedSet<string> sortedSet2 = new SortedSet<string>(currentProfileSaveData.ExhibitsRevealed);
		foreach (string item2 in gameRun.Stats.ExhibitsRevealed)
		{
			if (ExhibitConfig.FromId(item2) != null)
			{
				sortedSet2.Add(item2);
			}
		}
		currentProfileSaveData.ExhibitsRevealed = sortedSet2.ToList();
		WriteSaveData(GetProfileFileName(CurrentSaveIndex.Value), SaveDataHelper.SerializeProfile(currentProfileSaveData, compress: true));
		TryDeleteSaveData(GetGameRunFileName(CurrentSaveIndex.Value), backup: false);
		GameRunSaveData = null;
		AppendGameRunHistory(gameRunRecord, bluePoint);
		return;
		IL_0200:
		string id = gameRun.Player.Id;
		if (gameRunRecord.ResultType != GameResultType.Failure)
		{
			UnlockAchievement("Normal" + id);
			if (gameRunRecord.Puzzles != PuzzleFlag.None)
			{
				UnlockAchievement(AchievementKey.PuzzleAny);
			}
			if (PuzzleFlags.IsAll(gameRunRecord.Puzzles))
			{
				UnlockAchievement(AchievementKey.Puzzle);
			}
			if (gameRunRecord.ResultType == GameResultType.TrueEnd)
			{
				UnlockAchievement("True" + id);
				if (PuzzleFlags.IsAll(gameRunRecord.Puzzles))
				{
					UnlockAchievement(AchievementKey.PuzzleTrue);
				}
				if (gameRunRecord.Difficulty == GameDifficulty.Lunatic)
				{
					UnlockAchievement("Lunatic" + id);
					if (PuzzleFlags.IsAll(gameRunRecord.Puzzles))
					{
						UnlockAchievement(AchievementKey.PuzzleLunatic);
					}
				}
				if (gameRunRecord.TotalSeconds <= 3600)
				{
					UnlockAchievement(AchievementKey.SpeedRun);
				}
			}
			ManaGroup mana = gameRun.BaseMana;
			if (mana.White >= 5)
			{
				UnlockAchievement(AchievementKey.White);
			}
			if (mana.Blue >= 5)
			{
				UnlockAchievement(AchievementKey.Blue);
			}
			if (mana.Black >= 5)
			{
				UnlockAchievement(AchievementKey.Black);
			}
			if (mana.Red >= 5)
			{
				UnlockAchievement(AchievementKey.Red);
			}
			if (mana.Green >= 5)
			{
				UnlockAchievement(AchievementKey.Green);
			}
			if (ManaColors.WUBRG.All((ManaColor c) => mana[c] > 0))
			{
				UnlockAchievement(AchievementKey.FiveColor);
			}
			if (gameRun.Stats.ShopConsumed == 0)
			{
				UnlockAchievement(AchievementKey.UseNoMoney);
			}
			if (gameRun.BaseDeck.Count <= 8)
			{
				UnlockAchievement(AchievementKey.LowCardsGameRun);
			}
			if (gameRun.Stats.NoExhibitFlag)
			{
				UnlockAchievement(AchievementKey.NoExhibits);
			}
		}
		goto IL_039b;
	}

	private void SaveProfileWithSettings(GameSettingsSaveData settings)
	{
		if (!CurrentSaveIndex.HasValue)
		{
			Debug.LogError("SaveIndex is not set, profile not saved");
			return;
		}
		ProfileSaveData currentProfileSaveData = _currentProfileSaveData;
		if (currentProfileSaveData == null)
		{
			Debug.LogError("CurrentProfileSaveData is null, profile not saved");
			return;
		}
		currentProfileSaveData.Settings = settings;
		WriteSaveData(GetProfileFileName(CurrentSaveIndex.Value), SaveDataHelper.SerializeProfile(currentProfileSaveData, compress: true));
	}

	public static bool TryLoadProfileSaveData(int index, out ProfileSaveData saveData)
	{
		string profileFileName = GetProfileFileName(index);
		if (!File.Exists(Path.Combine(PlatformHandler.GetSaveDataFolder(), profileFileName)))
		{
			saveData = null;
			return true;
		}
		try
		{
			byte[] bytes = File.ReadAllBytes(Path.Combine(PlatformHandler.GetSaveDataFolder(), profileFileName));
			saveData = SaveDataHelper.DeserializeProfile(bytes);
			saveData?.Settings?.MigrateLegacyTurboMode();
			return true;
		}
		catch (Exception exception)
		{
			Debug.LogError("Failed to load " + profileFileName);
			Debug.LogException(exception);
			saveData = null;
			return false;
		}
	}

	public static GameRunSaveDataLoadResult TryLoadGameRunSaveData(int index, out GameRunSaveData saveData)
	{
		string gameRunFileName = GetGameRunFileName(index);
		string path = Path.Combine(PlatformHandler.GetSaveDataFolder(), gameRunFileName);
		if (!File.Exists(path))
		{
			saveData = null;
			return GameRunSaveDataLoadResult.NotFound;
		}
		try
		{
			byte[] bytes = File.ReadAllBytes(path);
			saveData = SaveDataHelper.DeserializeGameRun(bytes);
			if (!IsVersionMatches(saveData))
			{
				return GameRunSaveDataLoadResult.VersionMismatch;
			}
			return GameRunSaveDataLoadResult.Success;
		}
		catch (Exception exception)
		{
			Debug.LogError("Failed to load " + gameRunFileName);
			Debug.LogException(exception);
			saveData = null;
			return GameRunSaveDataLoadResult.Failed;
		}
	}

	private static bool IsVersionMatches(GameRunSaveData saveData)
	{
		if (!SemVer.TryParse(saveData.GameVersion, out var semVer))
		{
			Debug.Log("[Profile] Cannot get game-run save data version, discarded.");
			return false;
		}
		if (!SemVer.TryParse(VersionInfo.Current.Version, out var semVer2))
		{
			Debug.Log("[Profile] Cannot get player version, game-run save data discarded");
			return false;
		}
		if (!semVer.EqualsWithoutCount(semVer2))
		{
			Debug.Log($"[Profile] Game-run save data major version mismatch ({semVer} vs {semVer2}), save data discarded");
			return false;
		}
		return true;
	}

	private void SaveGameRun(GameRunSaveData data, bool normalSave = true)
	{
		data.SaveTimestamp = Utils.ToIso8601Timestamp(DateTime.Now);
		if (normalSave)
		{
			data.PlayedSeconds = Singleton<GameMaster>.Instance.CurrentGameRunPlayedSeconds;
		}
		VersionInfo current = VersionInfo.Current;
		data.GameVersion = current.Version;
		data.GameRevision = current.Revision;
		if (!CurrentSaveIndex.HasValue)
		{
			Debug.LogError("SaveIndex is not set, game-run not saved");
			return;
		}
		WriteSaveData(GetGameRunFileName(CurrentSaveIndex.Value), SaveDataHelper.SerializeGameRun(data, compress: true));
		GameRunSaveData = data;
		if (normalSave)
		{
			UiManager.GetPanel<SystemBoard>().ShowGameSaveHint();
		}
	}

	private static void RevealCardRecursive(ProfileSaveData profile, string id)
	{
		if (id.EndsWith('+'))
		{
			string text = id;
			id = text.Substring(0, text.Length - 1);
		}
		CardConfig cardConfig = CardConfig.FromId(id);
		if (cardConfig == null)
		{
			Debug.LogError("Cannot reveal card " + id + " which not exists");
			return;
		}
		List<string> cardsRevealed = profile.CardsRevealed;
		int num = cardsRevealed.LowerBound(id);
		if (num < cardsRevealed.Count && cardsRevealed[num].Equals(id))
		{
			return;
		}
		cardsRevealed.Insert(num, id);
		foreach (string relativeCard in cardConfig.RelativeCards)
		{
			RevealCardRecursive(profile, relativeCard);
		}
	}

	public static void RevealCard(string cardId)
	{
		RevealCardRecursive(Singleton<GameMaster>.Instance.CurrentProfile ?? throw new InvalidOperationException("Cannot reveal card while profile is null"), cardId);
	}

	public static void RevealExhibit(string exhibitId)
	{
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		if (currentProfile == null)
		{
			throw new InvalidOperationException("Cannot reveal exhibit while profile is null");
		}
		List<string> exhibitsRevealed = currentProfile.ExhibitsRevealed;
		int num = exhibitsRevealed.LowerBound(exhibitId);
		if (num >= exhibitsRevealed.Count || !exhibitsRevealed[num].Equals(exhibitId))
		{
			exhibitsRevealed.Insert(num, exhibitId);
		}
		foreach (string relativeCard in ExhibitConfig.FromId(exhibitId).RelativeCards)
		{
			RevealCardRecursive(currentProfile, relativeCard);
		}
	}

	public static void RevealEnemyGroup(string enemyGroupId)
	{
		List<string> enemyGroupRevealed = (Singleton<GameMaster>.Instance.CurrentProfile ?? throw new InvalidOperationException("Cannot reveal enemy-group while profile is null")).EnemyGroupRevealed;
		int num = enemyGroupRevealed.LowerBound(enemyGroupId);
		if (num >= enemyGroupRevealed.Count || !enemyGroupRevealed[num].Equals(enemyGroupId))
		{
			enemyGroupRevealed.Insert(num, enemyGroupId);
		}
	}

	public static bool ShouldShowHint(string key)
	{
		return !(Singleton<GameMaster>.Instance.CurrentProfile ?? throw new InvalidOperationException("Cannot reveal enemy-group while profile is null")).HintStatus.ShownHints.Contains(key);
	}

	public static void MarkHintAsShown(string key)
	{
		if ((Singleton<GameMaster>.Instance.CurrentProfile ?? throw new InvalidOperationException("Cannot reveal enemy-group while profile is null")).HintStatus.ShownHints.Add(key))
		{
			Singleton<GameMaster>.Instance.SaveProfile();
		}
	}

	public static void ResetHints()
	{
		ProfileSaveData profileSaveData = Singleton<GameMaster>.Instance.CurrentProfile ?? throw new InvalidOperationException("Cannot reveal enemy-group while profile is null");
		profileSaveData.HintStatus.BattleHintShown = false;
		profileSaveData.HintStatus.ShownHints.Clear();
		Singleton<GameMaster>.Instance.SaveProfile();
	}

	public static List<GameRunRecordSaveData> GetGameRunHistory()
	{
		int? currentSaveIndex = Singleton<GameMaster>.Instance.CurrentSaveIndex;
		if (currentSaveIndex.HasValue)
		{
			int valueOrDefault = currentSaveIndex.GetValueOrDefault();
			string text = Path.Combine(PlatformHandler.GetSaveDataFolder(), GetHistoryFileName(valueOrDefault));
			try
			{
				return File.Exists(text) ? SaveDataHelper.DeserializeGameRunHistory(File.ReadAllBytes(text)) : new List<GameRunRecordSaveData>();
			}
			catch (Exception exception)
			{
				Debug.LogError("[GameMaster] Failed to load game-run history at '" + text + "'");
				Debug.LogException(exception);
				return new List<GameRunRecordSaveData>();
			}
		}
		Debug.LogError("[GameMaster] Cannot get game-run history while profile is null");
		return new List<GameRunRecordSaveData>();
	}

	public static void UnlockDifficulty()
	{
		ProfileSaveData currentProfileSaveData = Singleton<GameMaster>.Instance._currentProfileSaveData;
		if (currentProfileSaveData == null)
		{
			Debug.LogError("CurrentProfileSaveData is null, profile not saved");
			return;
		}
		PlayerUnit[] selectablePlayers = LBoL.Core.Library.GetSelectablePlayers();
		foreach (PlayerUnit chara in selectablePlayers)
		{
			CharacterStatsSaveData characterStatsSaveData = currentProfileSaveData.CharacterStats.FirstOrDefault((CharacterStatsSaveData s) => s.CharacterId == chara.Id);
			if (characterStatsSaveData == null)
			{
				characterStatsSaveData = new CharacterStatsSaveData
				{
					CharacterId = chara.Id,
					HighestPerfectSuccessDifficulty = GameDifficulty.Lunatic
				};
				currentProfileSaveData.CharacterStats = (from s in currentProfileSaveData.CharacterStats.Concat(new CharacterStatsSaveData[1] { characterStatsSaveData })
					orderby s.CharacterId
					select s).ToArray();
			}
			else
			{
				characterStatsSaveData.HighestPerfectSuccessDifficulty = GameDifficulty.Lunatic;
			}
		}
		Singleton<GameMaster>.Instance.SaveProfile();
	}

	private void TriggerSettingsChanged(GameSettingsSaveData settings)
	{
		SaveProfileWithSettings(settings);
		SettingsChanged?.Invoke(settings);
	}

	private GameSettingsSaveData TryGetGameSettings()
	{
		ProfileSaveData currentProfileSaveData = _currentProfileSaveData;
		if (currentProfileSaveData == null)
		{
			Debug.LogError("Cannot fetch game settings while profile is empty");
			return null;
		}
		return currentProfileSaveData.Settings;
	}

	public static void SaveKeyboardBindings(string actionId, string inputPath)
	{
		GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
		if (inputPath != null)
		{
			gameSettingsSaveData.KeyboardBindings[actionId] = inputPath;
		}
		else
		{
			gameSettingsSaveData.KeyboardBindings.Remove(actionId);
		}
		Singleton<GameMaster>.Instance.SaveProfile();
		Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
	}

	public static IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> GetGamepadButtonBindings()
	{
		return GamepadFaceButtonBindings.Normalize(Singleton<GameMaster>.Instance._currentProfileSaveData?.Settings?.GamepadButtonBindings);
	}

	public static bool TryGetGamepadButtonBindings(out IReadOnlyDictionary<GamepadFaceButton, GamepadFaceButton> bindings)
	{
		GameMaster gameMaster = UnityEngine.Object.FindFirstObjectByType<GameMaster>();
		if (gameMaster == null)
		{
			bindings = null;
			return false;
		}
		bindings = GamepadFaceButtonBindings.Normalize(gameMaster._currentProfileSaveData?.Settings?.GamepadButtonBindings);
		return true;
	}

	public static GamepadFaceButton GetGamepadPhysicalButton(GamepadFaceButton logical)
	{
		return GetGamepadButtonBindings()[logical];
	}

	public static void SaveGamepadButtonBinding(GamepadFaceButton logical, GamepadFaceButton physical)
	{
		GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
		Dictionary<GamepadFaceButton, GamepadFaceButton> bindings = GamepadFaceButtonBindings.SwapTo(gameSettingsSaveData.GamepadButtonBindings, logical, physical);
		gameSettingsSaveData.GamepadButtonBindings = GamepadFaceButtonBindings.ToSaveData(bindings);
		Singleton<GameMaster>.Instance.SaveProfile();
		Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		UiManager.LoadGamepadButtonBindings(gameSettingsSaveData.GamepadButtonBindings);
		GamepadInputFormatter.RefreshAllLoadedTexts();
	}

	public static void ClearGamepadButtonBindings()
	{
		GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
		gameSettingsSaveData.GamepadButtonBindings = GamepadFaceButtonBindings.CreateDefaultSaveData();
		Singleton<GameMaster>.Instance.SaveProfile();
		Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		UiManager.LoadGamepadButtonBindings(gameSettingsSaveData.GamepadButtonBindings);
		GamepadInputFormatter.RefreshAllLoadedTexts();
	}

	public static void ClearKeyboardBindings()
	{
		GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
		gameSettingsSaveData.KeyboardBindings.Clear();
		Singleton<GameMaster>.Instance.SaveProfile();
		Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
		UiManager.LoadKeyboardBindings(gameSettingsSaveData.KeyboardBindings);
	}

	public static void SetPreferredCardIllustrator(string cardId, string illustratorId)
	{
		GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
		if (gameSettingsSaveData == null)
		{
			return;
		}
		CardConfig cardConfig = CardConfig.FromId(cardId);
		if (cardConfig == null)
		{
			Debug.LogError("Card config for " + cardId + " not found");
			return;
		}
		if (illustratorId == cardConfig.Illustrator || illustratorId == "")
		{
			gameSettingsSaveData.PreferredCardIllustrators.Remove(cardId);
		}
		else
		{
			if (!cardConfig.SubIllustrator.Contains(illustratorId))
			{
				Debug.LogError(illustratorId + " not in " + cardId + " sub-illustrators");
				return;
			}
			gameSettingsSaveData.PreferredCardIllustrators[cardId] = illustratorId;
		}
		Singleton<GameMaster>.Instance.SaveProfile();
		Singleton<GameMaster>.Instance.TriggerSettingsChanged(gameSettingsSaveData);
	}

	public static void SetPack(Card card, bool on)
	{
		SetPack(card.Config.Pack, on);
	}

	private static void SetPack(string packId, bool on)
	{
		if (packId.IsNullOrEmpty())
		{
			return;
		}
		GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
		if (gameSettingsSaveData != null)
		{
			List<string> packs = gameSettingsSaveData.Packs;
			if (packs.Contains(packId) && !on)
			{
				packs.Remove(packId);
				Singleton<GameMaster>.Instance.SaveProfile();
			}
			else if (!packs.Contains(packId) & on)
			{
				packs.Add(packId);
				Singleton<GameMaster>.Instance.SaveProfile();
			}
		}
	}

	public static string GetPreferredCardIllustrator(Card card)
	{
		return GetPreferredCardIllustrator(card.Id);
	}

	private static string GetPreferredCardIllustrator(string cardId)
	{
		GameSettingsSaveData gameSettingsSaveData = Singleton<GameMaster>.Instance.TryGetGameSettings();
		if (gameSettingsSaveData == null)
		{
			return null;
		}
		CardConfig cardConfig = CardConfig.FromId(cardId);
		if (cardConfig == null)
		{
			Debug.LogError("Card config for " + cardId + " not found");
			return null;
		}
		if (gameSettingsSaveData.PreferredCardIllustrators.TryGetValue(cardId, out var value))
		{
			if (cardConfig.SubIllustrator.Contains(value))
			{
				return value;
			}
			gameSettingsSaveData.PreferredCardIllustrators.Remove(cardId);
			Singleton<GameMaster>.Instance.SaveProfile();
			return null;
		}
		return null;
	}

	private IEnumerator RunStationDialog(List<StationDialogSource> dialogSource)
	{
		if (dialogSource.Count <= 0)
		{
			yield break;
		}
		foreach (StationDialogSource item in dialogSource)
		{
			yield return UiManager.GetPanel<VnPanel>().RunDialog(item.DialogName, new DialogStorage(), CurrentGameRun.DialogLibrary, RuntimeCommandHandler.Create(item.CommandHandler));
		}
	}

	private IEnumerator SwitchToStation(Station station)
	{
		yield return LBoL.Presentation.Environments.Environment.Instance.LoadEnvironment(station.Stage.Id, station.Level);
		UiManager.GetPanel<VnPanel>().SetNextButton(active: false);
		switch (station.Type)
		{
		case StationType.Enemy:
			yield return PreloadEnemyGroup(((BattleStation)station).EnemyGroup);
			break;
		case StationType.EliteEnemy:
			yield return PreloadEnemyGroup(((BattleStation)station).EnemyGroup);
			break;
		case StationType.Supply:
			UiManager.GetPanel<BackgroundPanel>().Show("Adventure");
			break;
		case StationType.Gap:
			UiManager.GetPanel<GapOptionsPanel>().Show((GapStation)station);
			LBoL.Presentation.Environments.Environment.EnterGapRoom();
			break;
		case StationType.Shop:
			yield return GameDirector.LoadLoreCharacterAsync(typeof(Takane), () =>
			{
				UiManager.GetPanel<ShopPanel>().Show((ShopStation)station);
			}).ToCoroutine();
			GameDirector.ShopChat();
			UiManager.GetPanel<UltimateSkillPanel>().HideInDialog();
			SetupShopTakaneGamepadNavigation(selectTakane: true, linkNextButton: false);
			break;
		case StationType.Adventure:
			UiManager.GetPanel<BackgroundPanel>().Show("Adventure");
			break;
		case StationType.Boss:
			yield return PreloadEnemyGroup(((BattleStation)station).EnemyGroup);
			break;
		case StationType.None:
			throw new InvalidOperationException("Enter station whose StationType == None");
		case StationType.Entry:
		{
			EntryStation entryStation = (EntryStation)station;
			if (entryStation.DebutAdventure != null)
			{
				if (CurrentGameRun.KaguyaInDebut)
				{
					yield return GameDirector.LoadLoreCharacterAsync(typeof(Eirin), ClickOnEirin).ToCoroutine();
					yield return GameDirector.LoadLoreCharacterAsync(typeof(Kaguya), ClickOnKaguya, 1).ToCoroutine();
				}
				else
				{
					yield return GameDirector.LoadLoreCharacterAsync(typeof(Eirin), ClickOnEirin).ToCoroutine();
				}
			}
			if (entryStation.Stage.DontAutoOpenMapInEntry)
			{
				GameDirector.HidePlayer();
			}
			break;
		}
		case StationType.Trade:
			UiManager.GetPanel<BackgroundPanel>().Show("Adventure");
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case StationType.Select:
		case StationType.BattleAdvTest:
			break;
		}
	}

	private IEnumerator SwitchToStationFromSave(Station station)
	{
		yield return LBoL.Presentation.Environments.Environment.Instance.LoadEnvironment(station.Stage.Id, station.Level);
		UiManager.GetPanel<VnPanel>().SetNextButton(active: false);
		if (station is IAdventureStation)
		{
			UiManager.GetPanel<BackgroundPanel>().Show("Adventure");
		}
	}

	private void SetupShopTakaneGamepadNavigation(bool selectTakane, bool linkNextButton)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice != InputDeviceType.Gamepad)
		{
			return;
		}
		UnitView unitView = GameDirector.Enemies.FirstOrDefault();
		if (!(unitView?.StatusWidget?.UnitCursor == null))
		{
			GamepadButtonCursor unitCursor = unitView.StatusWidget.UnitCursor;
			unitCursor.transform.SetParent(unitView.StatusWidget.transform.parent, worldPositionStays: true);
			unitCursor.ShowMoveButtonHints = false;
			unitView.StatusWidget.ForceCursorVisible = true;
			unitCursor.gameObject.SetActive(value: true);
			GamepadNavigationOrigin gamepadNavigationOrigin = unitCursor.gameObject.GetComponent<GamepadNavigationOrigin>();
			if (gamepadNavigationOrigin == null)
			{
				gamepadNavigationOrigin = unitCursor.gameObject.AddComponent<GamepadNavigationOrigin>();
			}
			gamepadNavigationOrigin.enabled = true;
			if (linkNextButton)
			{
				LinkShopTakaneAndNextButton(unitCursor.GetComponent<Selectable>());
			}
			if (selectTakane)
			{
				GamepadNavigationManager.AsnycSelectGameObject(unitCursor.gameObject, forceAsnyc: true);
			}
		}
	}

	private void LinkShopTakaneAndNextButton(Selectable takaneSelectable)
	{
		if (!(takaneSelectable == null))
		{
			Button nextButton = UiManager.GetPanel<VnPanel>().nextButton;
			if (!(nextButton == null))
			{
				takaneSelectable.navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnLeft = nextButton,
					selectOnRight = nextButton,
					selectOnUp = nextButton,
					selectOnDown = nextButton
				};
				nextButton.navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit,
					selectOnLeft = takaneSelectable,
					selectOnRight = takaneSelectable,
					selectOnUp = takaneSelectable,
					selectOnDown = takaneSelectable
				};
			}
		}
	}

	private void ClearShopTakaneGamepadNavigation()
	{
		ResetShopNextButtonNavigation();
		UnitView unitView = GameDirector.Enemies.FirstOrDefault();
		if (!(unitView?.StatusWidget?.UnitCursor == null))
		{
			GamepadButtonCursor unitCursor = unitView.StatusWidget.UnitCursor;
			GameObject gameObject = unitCursor.gameObject;
			gameObject.transform.SetParent(unitView.StatusWidget.transform, worldPositionStays: true);
			unitCursor.ResetButtonHints();
			GamepadNavigationOrigin component = gameObject.GetComponent<GamepadNavigationOrigin>();
			if (component != null)
			{
				GamepadNavigationManager.RemoveOrigin(component);
				UnityEngine.Object.Destroy(component);
			}
			Selectable component2 = gameObject.GetComponent<Selectable>();
			if (component2 != null)
			{
				component2.navigation = new Navigation
				{
					mode = Navigation.Mode.Automatic
				};
			}
			unitView.StatusWidget.ForceCursorVisible = false;
		}
	}

	private void ResetShopNextButtonNavigation()
	{
		Button nextButton = UiManager.GetPanel<VnPanel>().nextButton;
		if (!(nextButton == null))
		{
			nextButton.navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
		}
	}

	private void ClickOnEirin()
	{
		Debug.Log("Eirin Clicked.");
	}

	private void ClickOnKaguya()
	{
		Debug.Log("Kaguya Clicked.");
	}

	private IEnumerator RunInnerStation(Station station)
	{
		yield return RunStationDialog(station.PreDialogs);
		switch (station.Type)
		{
		case StationType.Enemy:
			yield return BattleStationFlow((BattleStation)station);
			break;
		case StationType.EliteEnemy:
			yield return BattleStationFlow((BattleStation)station);
			break;
		case StationType.Supply:
			yield return AdventureFlow((SupplyStation)station);
			break;
		case StationType.Gap:
			yield return GapStationFlow((GapStation)station);
			break;
		case StationType.Shop:
			GameDirector.EscapedPlayerGetBack();
			station.Finish();
			break;
		case StationType.Adventure:
			yield return AdventureFlow((AdventureStation)station);
			break;
		case StationType.Boss:
			yield return BattleStationFlow((BattleStation)station);
			break;
		case StationType.BattleAdvTest:
			GameDirector.EscapedPlayerGetBack();
			yield return BattleAdvTestStationFlow((BattleAdvTestStation)station);
			break;
		case StationType.Entry:
		{
			GameDirector.EscapedPlayerGetBack(withAnimation: false);
			EntryStation entryStation = (EntryStation)station;
			bool flag = false;
			if (entryStation.DebutAdventure != null)
			{
				yield return AdventureFlow(entryStation);
				flag = true;
			}
			else
			{
				entryStation.Finish();
			}
			if (flag)
			{
				GameDirector.DebutChat(CurrentGameRun.KaguyaInDebut, CurrentGameRun.Player.GetName().ToString(UnitNameStyle.Short));
			}
			if (entryStation.Stage.DontAutoOpenMapInEntry)
			{
				yield return new WaitForSecondsRealtime(1f);
				GameDirector.RevealPlayer(withStatus: false);
				GameDirector.PlayerDebutAnimation();
			}
			else
			{
				UiManager.GetPanel<MapPanel>().Show();
			}
			break;
		}
		case StationType.Select:
			GameDirector.EscapedPlayerGetBack();
			yield return SelectStationFlow((SelectStation)station);
			break;
		case StationType.Trade:
			yield return AdventureFlow((TradeStation)station);
			break;
		case StationType.None:
			throw new InvalidOperationException("Enter station whose StationType == None");
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (station.GameRun.Player.IsDead)
		{
			EndGameProcedure(station.GameRun);
		}
		else if (station.IsNormalEnd && !station.GameRun.CanEnterTrueEnding())
		{
			EndGameProcedure(station.GameRun);
		}
		else if (station.IsTrueEnd)
		{
			EndGameProcedure(station.GameRun);
		}
		else
		{
			yield return EndStationFlow(station);
		}
	}

	private static bool ShouldShowGameResult(Station station)
	{
		if (!station.GameRun.Player.IsDead && (!station.IsNormalEnd || station.GameRun.CanEnterTrueEnding()))
		{
			return station.IsTrueEnd;
		}
		return true;
	}

	private IEnumerator EndStationFlow(Station station, bool skipBossReward = false)
	{
		if (station.IsStageEnd)
		{
			UiManager.GetPanel<VnPanel>().SetNextButton(active: true, 1, RequestEnterNextStage);
		}
		else if (station.GameRun.MapMode == GameRunMapMode.TeleportBoss)
		{
			UiManager.GetPanel<VnPanel>().SetNextButton(active: true, 0, TeleportToBossNode);
		}
		else
		{
			UiManager.GetPanel<VnPanel>().SetNextButton(active: true, 0, () =>
			{
				UiManager.Show<MapPanel>();
				int? nextButtonStringIndex = UiManager.GetPanel<VnPanel>().NextButtonStringIndex;
				if (nextButtonStringIndex != 0 && nextButtonStringIndex != 1 && ShowBriefHint && ShouldShowHint("SkipReward"))
				{
					UiManager.GetPanel<HintPanel>().Show(new HintPayload
					{
						HintKey = "SkipReward"
					});
					MarkHintAsShown("SkipReward");
				}
			});
		}
		if (!station.GameRun.Player.IsDead && station is BattleStation battleStation)
		{
			if (battleStation is BossStation bossStation && !skipBossReward)
			{
				UiManager.GetPanel<VnPanel>().SetNextButton(active: false);
				bossStation.GenerateBossRewards();
				Exhibit[] bossRewards = bossStation.BossRewards;
				if (bossRewards != null && !bossRewards.Empty())
				{
					BossExhibitPanel bossPanel = UiManager.GetPanel<BossExhibitPanel>();
					bossPanel.Show(bossRewards);
					yield return new WaitWhile(() => bossPanel.IsVisible);
				}
			}
			battleStation.GenerateRewards();
			if (!battleStation.Rewards.Empty())
			{
				UiManager.GetPanel<RewardPanel>().Show(new ShowRewardContent
				{
					Station = station,
					ShowNextButton = false
				});
				if (ShowBriefHint && ShouldShowHint("Reward"))
				{
					UiManager.GetPanel<HintPanel>().Show(new HintPayload
					{
						HintKey = "Reward"
					});
					MarkHintAsShown("Reward");
				}
			}
		}
		if (station.Type == StationType.Shop)
		{
			UiManager.GetPanel<VnPanel>().SetNextButton(active: true, 2, null, selectForGamepad: false);
			SetupShopTakaneGamepadNavigation(selectTakane: true, linkNextButton: true);
		}
		if (station.Type == StationType.Gap)
		{
			List<StationReward> rewards = station.Rewards;
			if (rewards != null && rewards.Count > 0)
			{
				UiManager.GetPanel<RewardPanel>().Show(new ShowRewardContent
				{
					Station = station
				});
			}
		}
	}

	private void LeaveStation(Station station)
	{
		UiManager.Hide<RewardPanel>();
		switch (station.Type)
		{
		case StationType.Enemy:
			ClearUnitLayer();
			break;
		case StationType.EliteEnemy:
			ClearUnitLayer();
			break;
		case StationType.Supply:
			UiManager.Hide<BackgroundPanel>();
			UiManager.GetPanel<VnPanel>().HideContent();
			break;
		case StationType.Gap:
			UiManager.Hide<GapOptionsPanel>(transition: false);
			LBoL.Presentation.Environments.Environment.LeaveGapRoom();
			break;
		case StationType.Shop:
			ClearShopTakaneGamepadNavigation();
			UiManager.Hide<ShopPanel>(transition: false);
			GameDirector.StopLoreChat();
			ClearUnitLayer();
			UiManager.GetPanel<UltimateSkillPanel>().ShowInDialog();
			break;
		case StationType.Adventure:
			UiManager.Hide<BackgroundPanel>();
			UiManager.GetPanel<VnPanel>().HideContent();
			break;
		case StationType.Boss:
			ClearUnitLayer();
			break;
		case StationType.None:
			throw new InvalidOperationException("Enter station whose StationType == None");
		case StationType.BattleAdvTest:
			ClearUnitLayer();
			break;
		case StationType.Entry:
			UiManager.GetPanel<VnPanel>().HideContent();
			GameDirector.StopLoreChat();
			ClearUnitLayer();
			break;
		case StationType.Select:
			UiManager.GetPanel<VnPanel>().HideContent();
			break;
		case StationType.Trade:
			UiManager.Hide<BackgroundPanel>();
			UiManager.GetPanel<VnPanel>().HideContent();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private IEnumerator PreloadEnemyGroup(EnemyGroup group)
	{
		GameDirector.MovePlayer(group.PlayerRootV2);
		foreach (EnemyUnit item in group)
		{
			yield return GameDirector.LoadEnemyAsync(item, group.FormationName).ToCoroutine();
		}
		GameDirector.HideAll();
	}

	private IEnumerator BattleStationFlow(BattleStation battleStation)
	{
		if (Singleton<GameDirector>.Instance.PlayerEscaping)
		{
			GameDirector.EscapedPlayerGetBack();
		}
		else
		{
			GameDirector.RevealPlayer(withStatus: false);
			GameDirector.PlayerDebutAnimation();
		}
		GameRunController gameRun = battleStation.GameRun;
		EnemyGroup enemyGroup = battleStation.EnemyGroup;
		if (!enemyGroup.Hidden)
		{
			GameDirector.RevealAllEnemies(withStatus: false);
			GameDirector.AllEnemiesDebutAnimation();
		}
		yield return new WaitForSeconds(enemyGroup.DebutTime);
		string preBattleDialogName = enemyGroup.PreBattleDialogName;
		string postBattleDialogName = enemyGroup.PostBattleDialogName;
		DialogStorage storage = new DialogStorage();
		if (!string.IsNullOrWhiteSpace(preBattleDialogName) && (!preBattleDialogName.StartsWith("Story") || battleStation.GameRun.Mode == GameMode.StoryMode))
		{
			yield return UiManager.GetPanel<VnPanel>().RunDialog("Battle/" + preBattleDialogName, storage, gameRun.DialogLibrary, RuntimeCommandHandler.Create(battleStation));
		}
		yield return BattleFlow(enemyGroup);
		if (!gameRun.Player.IsDead && gameRun.Status != GameRunStatus.Failure)
		{
			bool runAnyPostBattleDialog = false;
			if (gameRun.Player.IsAlive && !string.IsNullOrWhiteSpace(postBattleDialogName) && (!postBattleDialogName.StartsWith("Story") || battleStation.GameRun.Mode == GameMode.StoryMode))
			{
				runAnyPostBattleDialog = true;
				yield return UiManager.GetPanel<VnPanel>().RunDialog("Battle/" + postBattleDialogName, storage, gameRun.DialogLibrary, RuntimeCommandHandler.Create(battleStation));
			}
			if (!runAnyPostBattleDialog && battleStation is BossStation && battleStation.Stage.IsNormalFinalStage && gameRun.Stages.Any((Stage s) => s.IsTrueEndFinalStage))
			{
				yield return UiManager.GetPanel<VnPanel>().RunDialog("Battle/IntoFinal", storage, gameRun.DialogLibrary, RuntimeCommandHandler.Create(battleStation));
			}
			battleStation.Finish();
			GameRunSaveData gameRunSaveData = gameRun.Save();
			gameRunSaveData.Timing = SaveTiming.BattleFinish;
			gameRunSaveData.EnteredStationType = battleStation.Type;
			gameRunSaveData.BattleStationEnemyGroup = battleStation.EnemyGroupEntry.Id;
			gameRunSaveData.RewardsReplaceWithMoney = battleStation.RewardsReplaceWithMoney;
			SaveGameRun(gameRunSaveData);
		}
	}

	private IEnumerator BattleStationFlowFromEndSave(BattleStation battleStation, SaveTiming saveTiming)
	{
		yield return EndStationFlow(battleStation, saveTiming == SaveTiming.AfterBossReward);
	}

	private IEnumerator BattleAdvTestStationFlow(BattleAdvTestStation station)
	{
		SelectDebugPanel panel = UiManager.GetPanel<SelectDebugPanel>();
		panel.Show(station);
		yield return new WaitWhile(() => panel.IsVisible);
		GameRunController gameRun = station.GameRun;
		EnemyGroup group = station.EnemyGroup;
		Adventure adventure = station.Adventure;
		if (group != null)
		{
			if (!group.Environment.IsNullOrEmpty())
			{
				yield return LBoL.Presentation.Environments.Environment.Instance.LoadEnvironment(group.Environment);
			}
			GameDirector.MovePlayer(group.PlayerRootV2);
			foreach (EnemyUnit item in group)
			{
				yield return GameDirector.LoadEnemyAsync(item, group.FormationName).ToCoroutine();
			}
			GameDirector.PlayerDebutAnimation();
			GameDirector.AllEnemiesDebutAnimation();
			EnemyGroup enemyGroup = station.EnemyGroup;
			yield return new WaitForSeconds(enemyGroup.DebutTime);
			string preBattleDialogName = enemyGroup.PreBattleDialogName;
			string postBattleDialogName = enemyGroup.PostBattleDialogName;
			DialogStorage storage = new DialogStorage();
			if (!string.IsNullOrWhiteSpace(preBattleDialogName) && (!preBattleDialogName.StartsWith("Story") || station.GameRun.Mode == GameMode.StoryMode))
			{
				yield return UiManager.GetPanel<VnPanel>().RunDialog("Battle/" + preBattleDialogName, storage, gameRun.DialogLibrary, RuntimeCommandHandler.Create(station));
			}
			yield return BattleFlow(enemyGroup);
			if (gameRun.Player.IsAlive && !string.IsNullOrWhiteSpace(postBattleDialogName) && (!postBattleDialogName.StartsWith("Story") || station.GameRun.Mode == GameMode.StoryMode))
			{
				yield return UiManager.GetPanel<VnPanel>().RunDialog("Battle/" + postBattleDialogName, storage, gameRun.DialogLibrary, RuntimeCommandHandler.Create(station));
			}
			station.Finish();
		}
		else if (adventure != null)
		{
			UiManager.GetPanel<BackgroundPanel>().Show("Adventure");
			yield return AdventureFlow(station);
			UiManager.Hide<BackgroundPanel>();
			UiManager.GetPanel<VnPanel>().HideContent();
		}
		else
		{
			station.Finish();
		}
		if (station.GameRun.Player.IsAlive)
		{
			List<StationReward> rewards = station.Rewards;
			if (rewards != null && !rewards.Empty())
			{
				UiManager.GetPanel<RewardPanel>().Show(new ShowRewardContent
				{
					Station = station,
					ShowNextButton = false
				});
			}
		}
	}

	private IEnumerator GapStationFlow(GapStation gapStation)
	{
		yield return UiManager.GetPanel<GapOptionsPanel>().WaitUntilOptionSelected();
		yield return RunStationDialog(gapStation.PostDialogs);
		gapStation.Finish();
	}

	private IEnumerator SelectStationFlow(SelectStation selectStation)
	{
		EnemyUnit[] opponents = selectStation.Opponents;
		DialogStorage storage = new DialogStorage();
		int num = 0;
		EnemyUnit[] array = opponents;
		foreach (EnemyUnit enemyUnit in array)
		{
			num++;
			storage.SetValue($"$opponent{num}", enemyUnit.Name);
			storage.SetValue($"$name{num}", enemyUnit.GetName().ToString(colored: true));
		}
		int num2 = CurrentGameRun.RootRng.NextInt(1, opponents.Length);
		storage.SetValue("$randomIndex", num2);
		storage.SetValue("$randomName", opponents[num2 - 1].GetName().ToString(colored: true));
		yield return UiManager.GetPanel<VnPanel>().RunDialog("SelectOpponent", storage, CurrentGameRun.DialogLibrary);
		selectStation.Finish();
		float? num3 = (storage.TryGetValue<float>("$selection", out var result) ? new float?(result) : ((float?)null));
		if (!num3.HasValue)
		{
			Debug.LogError("SelectOpponent ended without selection");
			yield break;
		}
		int num4 = (int)num3.Value - 1;
		if (num4 < 0 || num4 >= opponents.Length)
		{
			Debug.LogError($"SelectOpponent ended with selection({num4}) out of range");
			yield break;
		}
		string id = opponents[num4].Config.Id;
		selectStation.Stage.SetBoss(id);
		UiManager.GetPanel<MapPanel>().FinalWidget.SetBoss(id);
	}

	private void ClearUnitLayer()
	{
		GameDirector.ClearEnemies();
	}

	private static void ShowErrorDialog(string error)
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			Text = error,
			Icon = MessageIcon.Error
		});
	}

	private static void ShowErrorDialogWithKey(string errorKey)
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = errorKey,
			Icon = MessageIcon.Error
		});
	}

	private static void ShowWarningDialogWithKey(string warningKey, [MaybeNull] string warningSubTextKey = null)
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = warningKey,
			SubTextKey = warningSubTextKey,
			Icon = MessageIcon.Warning
		});
	}

	public static void StartupEnterMainMenu(int? saveIndex)
	{
		Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoStartupEnterMainMenu(saveIndex));
	}

	public IEnumerator CoShowMuseum()
	{
		if (UiManager.HasPanel<MuseumPanel>())
		{
			MuseumPanel panel = UiManager.GetPanel<MuseumPanel>();
			if (panel.IsInitialized)
			{
				UiManager.Show<MuseumPanel>();
				panel.EnableInteraction();
				yield break;
			}
		}
		yield return UiManager.ShowLoading().ToCoroutine();
		if (!UiManager.HasPanel<MuseumPanel>())
		{
			yield return UiManager.LoadPanelAsync<MuseumPanel>("MainMenu").ToCoroutine();
		}
		MuseumPanel museumPanel = UiManager.GetPanel<MuseumPanel>();
		if (museumPanel.Initialization())
		{
			museumPanel.gameObject.SetActive(value: true);
			yield return null;
			museumPanel.gameObject.SetActive(value: false);
		}
		UiManager.Show<MuseumPanel>();
		yield return UiManager.HideLoading().ToCoroutine();
		museumPanel.EnableInteraction();
	}

	private static IEnumerator InitializeMuseumBeforeMainMenu()
	{
		if (!PlatformPresentationSettings.isActualSwitchRuntime && UiManager.HasPanel<MuseumPanel>())
		{
			MuseumPanel museumPanel = UiManager.GetPanel<MuseumPanel>();
			if (museumPanel.Initialization())
			{
				museumPanel.gameObject.SetActive(value: true);
				yield return null;
				museumPanel.gameObject.SetActive(value: false);
			}
		}
	}

	private IEnumerator CoStartupEnterMainMenu(int? saveIndex)
	{
		AsyncOperation loadAsync = SceneManager.LoadSceneAsync("GameRun");
		loadAsync.allowSceneActivation = false;
		while (loadAsync.progress < 0.9f)
		{
			yield return null;
		}
		yield return UiManager.ShowLoading().ToCoroutine();
		loadAsync.allowSceneActivation = true;
		while (!loadAsync.isDone)
		{
			yield return null;
		}
		yield return LoadMainMenuUiAsync().ToCoroutine();
		if (saveIndex.HasValue)
		{
			SelectProfile(saveIndex);
		}
		yield return InitializeMuseumBeforeMainMenu();
		ShowMainMenu();
		while (true)
		{
			UniTaskStatus status = GameEntry.GetAudioTask().Status;
			if (status == UniTaskStatus.Succeeded || status == UniTaskStatus.Faulted)
			{
				break;
			}
			yield return null;
		}
		yield return AudioManager.EnterMainMenuAsync().ToCoroutine();
		Status = GameMasterStatus.MainMenu;
		yield return UiManager.HideLoading().ToCoroutine();
		ShowCardId = false;
	}

	public static void RequestAbandonGameRun(bool skipResult = false)
	{
		GameRunSaveData gameRunSaveData = Singleton<GameMaster>.Instance.GameRunSaveData;
		if (gameRunSaveData == null)
		{
			UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
			return;
		}
		if (gameRunSaveData.Timing == SaveTiming.EnterMapNode && gameRunSaveData.EnteringNode == null)
		{
			ShowErrorDialogWithKey("CorruptedGameRunSaveData");
			return;
		}
		try
		{
			GameRunController gameRunController = GameRunController.Restore(gameRunSaveData, plusOne: false);
			if (gameRunController.Status != GameRunStatus.Running)
			{
				ShowErrorDialogWithKey("CannotRestoreEndedGameRun");
				return;
			}
			gameRunController.AbandonGameRun();
			GameRunRecordSaveData gameRunRecord = gameRunController.GameRunRecord;
			gameRunRecord.TotalSeconds = gameRunController.PlayedSeconds;
			GameStatisticData gameStatisticData = EndGameStatistics(gameRunController, gameRunRecord.ResultType);
			int exp = Singleton<GameMaster>.Instance._currentProfileSaveData.Exp;
			Singleton<GameMaster>.Instance.SaveProfileWithEndingGameRun(gameRunController, gameStatisticData.BluePoint, gameRunRecord);
			if (!skipResult)
			{
				Singleton<GameMaster>.Instance.StartCoroutine(CoAbandonGameRun(gameRunSaveData, exp, gameStatisticData));
			}
			else
			{
				UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
			}
		}
		catch (Exception exception)
		{
			ShowErrorDialogWithKey("CorruptedGameRunSaveData");
			Debug.LogException(exception);
			TryDeleteSaveData(GetGameRunFileName(Singleton<GameMaster>.Instance.CurrentSaveIndex.Value), backup: true);
			Singleton<GameMaster>.Instance.GameRunSaveData = null;
			UiManager.GetPanel<MainMenuPanel>().RefreshProfile();
		}
	}

	private static IEnumerator CoAbandonGameRun(GameRunSaveData saveData, int previousTotalExp, GameStatisticData data)
	{
		GameResultPanel panel = UiManager.GetPanel<GameResultPanel>();
		panel.Show(new GameResultData
		{
			PlayerId = saveData.Player.Name,
			Type = (saveData.IsNormalEndFinished ? GameResultType.TrueEndFail : GameResultType.Failure),
			PreviousTotalExp = previousTotalExp,
			BluePoint = data.BluePoint,
			ScoreDatas = data.ScoreDatas,
			DifficultyMultipler = data.DifficultyMultipler,
			DebugExp = data.DebugExp
		});
		yield return new WaitWhile(() => panel.IsVisible);
	}

	public static void StartGame(GameDifficulty difficulty, PuzzleFlag puzzles, PlayerUnit player, PlayerType playerType, Exhibit initExhibit, int? initMoneyOverride, IEnumerable<Card> deck, IEnumerable<Stage> stages, Type debutAdventureType, IEnumerable<JadeBox> jadeBoxes, GameMode gameMode = GameMode.FreeMode, bool showRandomResult = true)
	{
		StartGame(null, difficulty, puzzles, player, playerType, initExhibit, initMoneyOverride, deck, stages, debutAdventureType, jadeBoxes, gameMode, showRandomResult);
	}

	public static void StartGame(ulong? seed, GameDifficulty difficulty, PuzzleFlag puzzles, PlayerUnit player, PlayerType playerType, Exhibit initExhibit, int? initMoneyOverride, IEnumerable<Card> deck, IEnumerable<Stage> stages, Type debutAdventureType, IEnumerable<JadeBox> jadeBoxes, GameMode gameMode = GameMode.FreeMode, bool showRandomResult = true)
	{
		if (Singleton<GameMaster>.Instance.CurrentGameRun != null)
		{
			ShowErrorDialogWithKey("AlreadyInGameRun");
			return;
		}
		ProfileSaveData currentProfileSaveData = Singleton<GameMaster>.Instance._currentProfileSaveData;
		if (currentProfileSaveData == null)
		{
			ShowErrorDialogWithKey("CannotStartGameRunWithoutProfile");
			return;
		}
		GameRunController gameRun = GameRunController.Create(new GameRunStartupParameters
		{
			Mode = gameMode,
			ShowRandomResult = showRandomResult,
			Seed = seed,
			Difficulty = difficulty,
			Puzzles = puzzles,
			Player = player,
			PlayerType = playerType,
			InitExhibit = initExhibit,
			InitMoneyOverride = initMoneyOverride,
			Deck = deck,
			Stages = stages,
			DebutAdventureType = debutAdventureType,
			UserProfile = currentProfileSaveData,
			UnlockLevel = ExpHelper.GetLevelForTotalExp(currentProfileSaveData.Exp),
			JadeBoxes = jadeBoxes
		});
		UiManager.IsBlockingInput = true;
		Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoNewGameRun(gameRun));
		currentProfileSaveData.HasClearBonus = false;
		Singleton<GameMaster>.Instance.SaveProfile();
	}

	public static void RestoreGameRun(GameRunSaveData saveData)
	{
		if (Singleton<GameMaster>.Instance.CurrentGameRun != null)
		{
			ShowErrorDialogWithKey("AlreadyInGameRun");
			return;
		}
		if (saveData.Timing == SaveTiming.RunEnd)
		{
			ShowErrorDialogWithKey("CannotRestoreEndedGameRun");
			return;
		}
		UiManager.IsBlockingInput = true;
		Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoRestoreGameRun(saveData));
	}

	private IEnumerator CoNewGameRun(GameRunController gameRun)
	{
		try
		{
			yield return CoSetupGameRun(gameRun);
			yield return CoEnterNextStage();
			Status = GameMasterStatus.InGame;
			ShowPoseAnimation = true;
		}
		finally
		{
			UiManager.IsBlockingInput = false;
		}
	}

	private IEnumerator CoRestoreGameRun(GameRunSaveData saveData)
	{
		try
		{
			if (saveData.Timing == SaveTiming.EnterMapNode && saveData.EnteringNode == null)
			{
				Debug.LogError("[GameMaster] corrupted game-run save data: timing = EnterMapNode, EnteringNode = null");
				ShowErrorDialogWithKey("CorruptedGameRunSaveData");
				yield break;
			}
			if (saveData.Timing == SaveTiming.BattleFinish && saveData.BattleStationEnemyGroup == null)
			{
				Debug.LogError("[GameMaster] corrupted game-run save data: timing = BattleFinish, BattleStationEnemyGroup = null");
				ShowErrorDialogWithKey("CorruptedGameRunSaveData");
				yield break;
			}
			if (saveData.Timing == SaveTiming.Adventure && saveData.AdventureState == null)
			{
				Debug.LogError("[GameMaster] corrupted game-run save data: timing = Adventure, AdventureState = null");
				ShowErrorDialogWithKey("CorruptedGameRunSaveData");
				yield break;
			}
			GameRunController gameRun;
			try
			{
				gameRun = GameRunController.Restore(saveData);
				SaveGameRun(saveData, normalSave: false);
			}
			catch (Exception exception)
			{
				ShowErrorDialogWithKey("CorruptedGameRunSaveData");
				Debug.LogException(exception);
				yield break;
			}
			yield return CoSetupGameRun(gameRun);
			switch (saveData.Timing)
			{
			case SaveTiming.EnterMapNode:
			{
				MapNodeSaveData enteringNode = saveData.EnteringNode;
				MapNode mapNode = gameRun.CurrentMap.Nodes[enteringNode.X, enteringNode.Y];
				yield return CoEnterMapNode(mapNode, forced: true, save: false);
				break;
			}
			case SaveTiming.BattleFinish:
			case SaveTiming.AfterBossReward:
			{
				BattleStation battleStation = (BattleStation)gameRun.CurrentStation;
				yield return CoEnterBattleStationFromFinishingSave(battleStation, saveData.Timing);
				break;
			}
			case SaveTiming.Adventure:
				yield return CoEnterAdventureFromSave(gameRun.CurrentStation, saveData.AdventureState);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (gameRun.Status == GameRunStatus.Running)
			{
				Status = GameMasterStatus.InGame;
				ShowPoseAnimation = true;
				PlatformHandler.SetGameRunInfo(gameRun, Modding);
			}
		}
		finally
		{
			UiManager.IsBlockingInput = false;
		}
	}

	private IEnumerator CoSetupGameRun(GameRunController gameRun)
	{
		CurrentGameRun = gameRun;
		_currentGameRunStartTime = DateTime.Now;
		yield return UiManager.ShowLoading().ToCoroutine();
		yield return UniTask.WaitUntil(() => GameEntry.PostJobEnd).ToCoroutine();
		UnloadMainMenuUi();
		yield return CoLoadGameRunUi().ToCoroutine();
		yield return GameDirector.LoadPlayerAsync(gameRun.Player).ToCoroutine();
		gameRun.VisualTrigger = this;
		gameRun.AchievementHandler = this;
		gameRun.CardRevealed += (Card card) =>
		{
			RevealCard(card.Id);
		};
		gameRun.ExhibitRevealed += (Exhibit exhibit) =>
		{
			RevealExhibit(exhibit.Id);
		};
		gameRun.EnemyGroupRevealed += (EnemyGroup enemyGroup) =>
		{
			RevealEnemyGroup(enemyGroup.Id);
		};
		UiManager.EnterGameRun(gameRun);
	}

	public static void RequestEnterNextStage()
	{
		if (Singleton<GameMaster>.Instance.CurrentGameRun == null)
		{
			throw new InvalidOperationException("Not in game-run");
		}
		Button nextButton = UiManager.GetPanel<VnPanel>().nextButton;
		nextButton.interactable = false;
		nextButton.gameObject.SetActive(value: false);
		Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoEnterNextStage());
	}

	private IEnumerator CoEnterNextStage()
	{
		GameRunController gameRun = CurrentGameRun;
		yield return CoLeaveStation(gameRun.CurrentStation);
		try
		{
			gameRun.EnterNextStage();
		}
		catch (Exception exception)
		{
			Debug.LogError("GameRun.EnterNextStage failed");
			Debug.LogException(exception);
			yield break;
		}
		if (gameRun.CurrentStage.EnterWithSpecialPresentation)
		{
			GameDirector.FadeOutPlayerStatus();
			yield return LBoL.Presentation.Environments.Environment.Instance.IntoFinalTask().ToCoroutine();
		}
		MapNode startNode = gameRun.CurrentMap.StartNode;
		yield return CoEnterMapNode(startNode, forced: false, save: true);
	}

	public static void RequestEnterMapNode(int x, int y)
	{
		MapNode mapNode = (Singleton<GameMaster>.Instance.CurrentGameRun ?? throw new InvalidOperationException("Not in game-run")).CurrentMap.Nodes[x, y];
		if (mapNode.Status == MapNodeStatus.Active)
		{
			Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoEnterMapNode(mapNode, forced: false, save: true));
			return;
		}
		if (mapNode.Status == MapNodeStatus.CrossActive)
		{
			Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoEnterMapNode(mapNode, forced: false, save: true));
			return;
		}
		throw new InvalidOperationException($"Cannot enter map node ({x}, {y}) with status == {mapNode.Status}");
	}

	public static void TeleportToBossNode()
	{
		MapNode bossNode = (Singleton<GameMaster>.Instance.CurrentGameRun ?? throw new InvalidOperationException("Not in game-run")).CurrentMap.BossNode;
		if (bossNode == null)
		{
			throw new InvalidOperationException("Current map has no boss-node");
		}
		Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoTeleportToNode(bossNode));
	}

	private IEnumerator CoTeleportToNode(MapNode mapNode)
	{
		yield return UiManager.ShowLoading(0.2f).ToCoroutine();
		MapPanel panel = UiManager.GetPanel<MapPanel>();
		MapNodeWidget mapNodeWidget = panel.GetMapNodeWidget(mapNode.X, mapNode.Y);
		panel.EnterNode(mapNodeWidget);
		yield return CoEnterMapNode(mapNode, forced: false, save: true);
	}

	private IEnumerator CoEnterMapNode(MapNode mapNode, bool forced, bool save)
	{
		GameRunController gameRun = CurrentGameRun;
		yield return CoLeaveStation(gameRun.CurrentStation);
		GameRunSaveData data = gameRun.EnterMapNode(mapNode, forced);
		if (save)
		{
			SaveGameRun(data);
		}
		Station enteringStation = gameRun.CurrentStation;
		PlatformHandler.SetGameRunInfo(gameRun, Modding);
		if (UiManager.IsShowingLoading)
		{
			yield return AudioManager.EnterStageAsync(gameRun.CurrentStage.Level).ToCoroutine();
		}
		yield return CoEnterStation(enteringStation);
		string enemyId = null;
		if (gameRun.CurrentStation is BattleStation battleStation)
		{
			enemyId = battleStation.EnemyGroup.Id;
		}
		PlayMusic(mapNode.StationType, gameRun.CurrentStage.Level, enemyId, gameRun.CurrentStage.EternalStageMusic, gameRun.Mode == GameMode.StoryMode);
		yield return RunInnerStation(enteringStation);
	}

	private void PlayMusic(StationType stationType, int stageLevel, string enemyId, bool eternalStageMusic, bool storyMode)
	{
		switch (stationType)
		{
		case StationType.None:
			AudioManager.EnterStage(stageLevel);
			break;
		case StationType.Enemy:
			AudioManager.EnterStage(stageLevel);
			break;
		case StationType.EliteEnemy:
			if (eternalStageMusic || (storyMode && enemyId == "Sanyue"))
			{
				AudioManager.EnterStage(stageLevel);
				break;
			}
			AudioManager.EnterStage(stageLevel, intoLayer0: false);
			AudioManager.PlayEliteBgm(enemyId);
			break;
		case StationType.Supply:
			AudioManager.EnterStage(stageLevel, intoLayer0: false);
			break;
		case StationType.Gap:
			if (eternalStageMusic)
			{
				AudioManager.EnterStage(stageLevel);
				break;
			}
			AudioManager.EnterStage(stageLevel, intoLayer0: false);
			AudioManager.PlayGapBgm();
			break;
		case StationType.Shop:
			if (eternalStageMusic)
			{
				AudioManager.EnterStage(stageLevel);
				break;
			}
			AudioManager.EnterStage(stageLevel, intoLayer0: false);
			AudioManager.PlayShopBgm();
			break;
		case StationType.Adventure:
			AudioManager.EnterStage(stageLevel, intoLayer0: false);
			break;
		case StationType.Entry:
			AudioManager.EnterStage(stageLevel);
			break;
		case StationType.Select:
			AudioManager.EnterStage(stageLevel);
			break;
		case StationType.Trade:
			AudioManager.EnterStage(stageLevel, intoLayer0: false);
			break;
		case StationType.Boss:
			if (storyMode && _storyBossList.Contains(enemyId))
			{
				AudioManager.EnterStage(stageLevel);
				break;
			}
			AudioManager.EnterStage(stageLevel, intoLayer0: false);
			AudioManager.PlayBossBgm(enemyId);
			break;
		case StationType.BattleAdvTest:
			AudioManager.EnterStage(stageLevel);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private void PlayMusicFromSave(StationType stationType, int stageLevel)
	{
		if (stationType == StationType.Boss)
		{
			AudioManager.PlayAdventureBgm(2);
		}
		else
		{
			AudioManager.EnterStage(stageLevel);
		}
	}

	private IEnumerator CoLeaveStation(Station station)
	{
		if (station != null)
		{
			LeaveStation(station);
		}
		yield break;
	}

	private IEnumerator CoEnterStation(Station station)
	{
		yield return SwitchToStation(station);
		UiManager.GetPanel<SystemBoard>().EnterStation(station);
		if (UiManager.IsShowingLoading)
		{
			if (!CurrentProfile.OpeningPlayed)
			{
				VnPanel panel = UiManager.GetPanel<VnPanel>();
				panel.ResetComic();
				yield return panel.RunDialog("Opening", new DialogStorage(), new Yarn.Library(), null, null, null, new VnExtraSettings
				{
					HideLoadingBeforeStart = true
				});
				CurrentProfile.OpeningPlayed = true;
			}
			else
			{
				yield return UiManager.HideLoading(0.2f).ToCoroutine();
			}
		}
		MapPanel panel2 = UiManager.GetPanel<MapPanel>();
		if (panel2.IsVisible)
		{
			panel2.Hide();
			yield return new WaitForSeconds(0.2f);
		}
		if (station.Type == StationType.Shop && Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			SetupShopTakaneGamepadNavigation(selectTakane: true, linkNextButton: false);
		}
		if (station.Type == StationType.Boss)
		{
			ProfileSaveData currentProfileSaveData = Singleton<GameMaster>.Instance._currentProfileSaveData;
			if (currentProfileSaveData != null)
			{
				currentProfileSaveData.HasClearBonus = true;
			}
		}
		SaveProfile();
	}

	private IEnumerator CoEnterBattleStationFromFinishingSave(BattleStation battleStation, SaveTiming saveTiming)
	{
		yield return SwitchToStationFromSave(battleStation);
		UiManager.GetPanel<SystemBoard>().EnterStation(battleStation);
		if (UiManager.IsShowingLoading)
		{
			yield return AudioManager.EnterStageAsync(battleStation.GameRun.CurrentStage.Level).ToCoroutine();
			yield return UiManager.HideLoading(0.2f).ToCoroutine();
		}
		PlayMusicFromSave(battleStation.Type, battleStation.GameRun.CurrentStage.Level);
		if (ShouldShowGameResult(battleStation))
		{
			EndGameProcedure(battleStation.GameRun);
			yield break;
		}
		yield return BattleStationFlowFromEndSave(battleStation, saveTiming);
		if (ShouldShowGameResult(battleStation))
		{
			EndGameProcedure(battleStation.GameRun);
		}
	}

	private IEnumerator CoEnterAdventureFromSave(Station station, AdventureSaveData saveData)
	{
		yield return SwitchToStationFromSave(station);
		UiManager.GetPanel<SystemBoard>().EnterStation(station);
		if (UiManager.IsShowingLoading)
		{
			yield return AudioManager.EnterStageAsync(station.GameRun.CurrentStage.Level).ToCoroutine();
			yield return UiManager.HideLoading(0.2f).ToCoroutine();
		}
		PlayMusicFromSave(station.Type, station.GameRun.CurrentStage.Level);
		yield return AdventureRestoreFlow(station, saveData);
		if (station.GameRun.Player.IsDead)
		{
			EndGameProcedure(station.GameRun);
		}
		else if (station.IsNormalEnd && !station.GameRun.CanEnterTrueEnding())
		{
			EndGameProcedure(station.GameRun);
		}
		else if (station.IsTrueEnd)
		{
			EndGameProcedure(station.GameRun);
		}
		else
		{
			yield return EndStationFlow(station);
		}
	}

	public static void GameRunFailCheck()
	{
		GameRunController currentGameRun = Singleton<GameMaster>.Instance.CurrentGameRun;
		if (currentGameRun != null)
		{
			if (currentGameRun.Status == GameRunStatus.Failure)
			{
				EndGameProcedure(currentGameRun);
			}
		}
		else
		{
			Debug.LogError("GameRunFailCheck invoked without game-run");
		}
	}

	private static void EndGameProcedure(GameRunController gameRun)
	{
		Debug.Log($"[GameMaster] End game procedure, status = {gameRun.Status}");
		UiManager.Hide<SystemBoard>();
		UiManager.GetPanel<VnPanel>().Stop();
		gameRun.EnsureGameRunRecord();
		GameRunRecordSaveData gameRunRecord = gameRun.GameRunRecord;
		gameRunRecord.TotalSeconds = Singleton<GameMaster>.Instance.CurrentGameRunPlayedSeconds;
		GameStatisticData gameStatisticData = EndGameStatistics(gameRun, gameRunRecord.ResultType);
		int exp = Singleton<GameMaster>.Instance._currentProfileSaveData.Exp;
		Singleton<GameMaster>.Instance.SaveProfileWithEndingGameRun(gameRun, gameStatisticData.BluePoint, gameRunRecord);
		UiManager.GetPanel<SettingPanel>().SetReenterStationInteractable(interactable: false);
		Singleton<GameMaster>.Instance.StartCoroutine(CoShowResultAndLeaveGameRun(new GameResultData
		{
			PlayerId = gameRun.Player.Id,
			Type = gameRunRecord.ResultType,
			ScoreDatas = gameStatisticData.ScoreDatas,
			PreviousTotalExp = exp,
			BluePoint = gameStatisticData.BluePoint,
			DifficultyMultipler = gameStatisticData.DifficultyMultipler,
			DebugExp = gameStatisticData.DebugExp
		}));
	}

	private static IEnumerator CoShowResultAndLeaveGameRun(GameResultData data)
	{
		UiManager.GetPanel<UltimateSkillPanel>().Hide();
		GameResultPanel panel = UiManager.GetPanel<GameResultPanel>();
		panel.Show(data);
		yield return new WaitWhile(() => panel.IsVisible);
		LeaveGameRun();
	}

	private static GameStatisticData EndGameStatistics(GameRunController gameRun, GameResultType resultType)
	{
		int bluePoint = 0;
		GameRunStats stats = gameRun.Stats;
		List<ScoreData> scoreData = new List<ScoreData>();
		int num = stats.Stages.Sum((StageStats s) => s.NormalEnemyDefeated);
		int num2 = stats.Stages.Sum((StageStats s) => s.NormalEnemyBluePoint);
		if (num > 0 || num2 > 0)
		{
			scoreData.Add(new ScoreData
			{
				Id = "NormalEnemy",
				Num = num,
				TotalBluePoint = num2
			});
			bluePoint += num2;
		}
		foreach (var (stage, stageStats) in gameRun.Stages.Zip(stats.Stages))
		{
			if (stageStats.EliteEnemyDefeated > 0 || stageStats.EliteEnemyBluePoint > 0)
			{
				scoreData.Add(new ScoreData
				{
					Id = "EliteEnemy",
					NameArguments = new object[1] { stage.Name },
					DescriptionArguments = new object[1] { stage.Name },
					Num = stageStats.EliteEnemyDefeated,
					TotalBluePoint = stageStats.EliteEnemyBluePoint
				});
				bluePoint += stageStats.EliteEnemyBluePoint;
			}
		}
		int num3 = stats.Stages.Sum((StageStats s) => s.BossDefeated);
		int num4 = stats.Stages.Sum((StageStats s) => s.BossBluePoint);
		if (num3 > 0 || num4 > 0)
		{
			scoreData.Add(new ScoreData
			{
				Id = "Boss",
				Num = num3,
				TotalBluePoint = num4
			});
			bluePoint += num4;
		}
		int trivialColorCount = gameRun.BaseMana.TrivialColorCount;
		if (trivialColorCount >= 5)
		{
			AddStatData("Rainbow3");
		}
		else
		{
			switch (trivialColorCount)
			{
			case 4:
				AddStatData("Rainbow2");
				break;
			case 3:
				AddStatData("Rainbow1");
				break;
			}
		}
		if (stats.PlayerSuicide)
		{
			AddStatData("Suicide");
		}
		switch (resultType)
		{
		case GameResultType.TrueEnd:
			AddStatData("TrueEnd");
			break;
		case GameResultType.NormalEnd:
			AddStatData("NormalEnd");
			break;
		}
		if (stats.ContinuousTurnCount >= 5)
		{
			AddStatData("MyTurn2");
		}
		else if (stats.ContinuousTurnCount >= 3)
		{
			AddStatData("MyTurn1");
		}
		if (stats.PerfectElite > 0)
		{
			AddCountableStatData("PerfectElite", stats.PerfectElite);
		}
		if (stats.Bosses.Count > 0)
		{
			int num5 = gameRun.Stages.Count((Stage s) => !s.IsTrueEndFinalStage);
			if (stats.PerfectBoss == num5)
			{
				AddStatData("PerfectBossAll");
			}
			else if (stats.PerfectBoss > 0)
			{
				AddCountableStatData("PerfectBoss", stats.PerfectBoss);
			}
		}
		int count = gameRun.ExhibitRecord.Count;
		if (count >= 30)
		{
			AddStatData("Robber2");
		}
		else if (count >= 20)
		{
			AddStatData("Robber1");
		}
		int count2 = gameRun.BaseDeck.Count;
		if (count2 >= 40)
		{
			AddStatData("Librarian2");
		}
		else if (count2 >= 30)
		{
			AddStatData("Librarian1");
		}
		if (gameRun.BaseDeck.All((Card card) => card.Config.Rarity.CompareTo(Rarity.Rare) < 0))
		{
			AddStatData("Pauper");
		}
		if (gameRun.BaseDeck.Count((Card card) => card.CardType == CardType.Misfortune) >= 3)
		{
			AddStatData("Misfortune");
		}
		if ((from card in gameRun.BaseDeck
			group card by card.Id).All((IGrouping<string, Card> g) => g.Count() == 1))
		{
			AddStatData("Universe");
		}
		if (stats.MaxSingleAttackDamage >= 100)
		{
			AddStatData("OneHit");
		}
		if (stats.ShopConsumed >= 3000)
		{
			AddStatData("Rich3");
		}
		else if (stats.ShopConsumed >= 2000)
		{
			AddStatData("Rich2");
		}
		else if (stats.ShopConsumed >= 1000)
		{
			AddStatData("Rich1");
		}
		if (stats.MaxHpGained >= 40)
		{
			AddStatData("Food3");
		}
		else if (stats.MaxHpGained >= 30)
		{
			AddStatData("Food2");
		}
		else if (stats.MaxHpGained >= 20)
		{
			AddStatData("Food1");
		}
		if (resultType != GameResultType.Failure)
		{
			int num6 = PuzzleFlags.EnumerateComponents(gameRun.Puzzles).Count();
			if (num6 > 0)
			{
				AddCountableStatData("Puzzles", num6);
			}
		}
		int? tempDebugExp = TempDebugExp;
		int debugExp;
		if (tempDebugExp.HasValue)
		{
			int valueOrDefault = tempDebugExp.GetValueOrDefault();
			bluePoint += valueOrDefault;
			debugExp = valueOrDefault;
			TempDebugExp = null;
		}
		else
		{
			debugExp = 0;
		}
		float num7 = gameRun.Difficulty switch
		{
			GameDifficulty.Easy => 0.75f, 
			GameDifficulty.Normal => 1f, 
			GameDifficulty.Hard => 1.25f, 
			GameDifficulty.Lunatic => 1.5f, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		bluePoint = ((float)bluePoint * num7).RoundToInt(MidpointRounding.AwayFromZero);
		return new GameStatisticData
		{
			BluePoint = bluePoint,
			ScoreDatas = scoreData,
			DifficultyMultipler = num7,
			DebugExp = debugExp
		};
		void AddCountableStatData(string id, int num9)
		{
			int? num8 = BluePointConfig.FromId(id)?.BluePoint;
			if (num8.HasValue)
			{
				int valueOrDefault2 = num8.GetValueOrDefault();
				bluePoint += num9 * valueOrDefault2;
				scoreData.Add(new ScoreData
				{
					Id = id,
					Num = num9,
					TotalBluePoint = num9 * valueOrDefault2
				});
			}
			else
			{
				Debug.LogError("[GameResult] Cannot find BluePointConfig." + id + " or its BluePoint is not set");
			}
		}
		void AddStatData(string id)
		{
			int? num8 = BluePointConfig.FromId(id)?.BluePoint;
			if (num8.HasValue)
			{
				int valueOrDefault2 = num8.GetValueOrDefault();
				bluePoint += valueOrDefault2;
				scoreData.Add(new ScoreData
				{
					Id = id,
					TotalBluePoint = valueOrDefault2
				});
			}
			else
			{
				Debug.LogError("[GameResult] Cannot find BluePointConfig." + id + " or its BluePoint is not set");
			}
		}
	}

	public static void LeaveGameRun()
	{
		GameDirector.StopLoreChat();
		Singleton<GameMaster>.Instance.StopAllCoroutines();
		Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoLeaveGameRun());
	}

	private IEnumerator CoLeaveGameRun()
	{
		if (CurrentGameRun == null)
		{
			throw new InvalidOperationException("Not in game-run");
		}
		yield return UiManager.ShowLoading().ToCoroutine();
		if (CurrentGameRun.Battle != null)
		{
			UiManager.LeaveBattle();
		}
		UiManager.LeaveGameRun();
		CurrentGameRun = null;
		LBoL.Presentation.Environments.Environment.Instance.ClearEnvironment();
		GameDirector.ClearAll();
		UnloadGameRunUi();
		GC.Collect();
		Resources.UnloadUnusedAssets();
		yield return LoadMainMenuUiAsync().ToCoroutine();
		yield return InitializeMuseumBeforeMainMenu();
		ShowMainMenu();
		yield return AudioManager.EnterMainMenuAsync().ToCoroutine();
		Status = GameMasterStatus.MainMenu;
		yield return UiManager.HideLoading().ToCoroutine();
	}

	public static void RequestReenterStation()
	{
		GameMaster instance = Singleton<GameMaster>.Instance;
		if (instance.CurrentGameRun?.CurrentStation != null)
		{
			GameRunSaveData gameRunSaveData = instance.GameRunSaveData;
			if (gameRunSaveData != null)
			{
				SaveTiming timing = gameRunSaveData.Timing;
				if (timing != SaveTiming.EnterMapNode && timing != SaveTiming.BattleFinish && timing != SaveTiming.AfterBossReward && timing != SaveTiming.Adventure)
				{
					Debug.LogError($"Cannot restart with SaveData.Timing={gameRunSaveData.Timing}");
					return;
				}
				instance.StopAllCoroutines();
				instance.StartCoroutine(instance.CoReenterStation(gameRunSaveData));
				GameDirector.ClearDoremyEnvironment();
				return;
			}
		}
		Debug.LogError("Cannot reenter station while not in station");
	}

	public static void RequestSaveGameRunInAdventure(AdventureSaveData advSaveData)
	{
		GameMaster instance = Singleton<GameMaster>.Instance;
		GameRunController currentGameRun = instance.CurrentGameRun;
		if (currentGameRun == null)
		{
			Debug.LogError("Cannot save adventure while not in adventure");
		}
		else if (currentGameRun.CurrentStation is IAdventureStation { Adventure: not null })
		{
			GameRunSaveData gameRunSaveData = currentGameRun.Save();
			gameRunSaveData.Timing = SaveTiming.Adventure;
			gameRunSaveData.EnteredStationType = currentGameRun.CurrentStation.Type;
			gameRunSaveData.AdventureState = advSaveData;
			instance.SaveGameRun(gameRunSaveData);
		}
		else
		{
			Debug.LogError("Cannot save adveture while not in IAdventureStation");
		}
	}

	private IEnumerator CoReenterStation(GameRunSaveData saveData)
	{
		yield return UiManager.ShowLoading().ToCoroutine();
		if (CurrentGameRun.Battle != null)
		{
			UiManager.LeaveBattle();
		}
		UiManager.LeaveGameRun();
		CurrentGameRun = null;
		GameDirector.ClearAll();
		UnloadGameRunUi();
		GC.Collect();
		Resources.UnloadUnusedAssets();
		LBoL.Presentation.Environments.Environment.Instance.ClearEnvironment();
		GameRunController gameRun = GameRunController.Restore(saveData);
		SaveGameRun(saveData, normalSave: false);
		yield return CoSetupGameRun(gameRun);
		if (saveData.Timing == SaveTiming.EnterMapNode)
		{
			MapNodeSaveData enteringNode = saveData.EnteringNode;
			MapNode mapNode = gameRun.CurrentMap.Nodes[enteringNode.X, enteringNode.Y];
			yield return CoEnterMapNode(mapNode, forced: true, save: false);
		}
		else
		{
			SaveTiming timing = saveData.Timing;
			if (timing == SaveTiming.BattleFinish || timing == SaveTiming.AfterBossReward)
			{
				BattleStation battleStation = (BattleStation)gameRun.CurrentStation;
				yield return CoEnterBattleStationFromFinishingSave(battleStation, saveData.Timing);
			}
			else if (saveData.Timing == SaveTiming.Adventure)
			{
				if (gameRun.CurrentStation is AdventureStation station)
				{
					yield return CoEnterAdventureFromSave(station, saveData.AdventureState);
				}
				else if (gameRun.CurrentStation is SupplyStation station2)
				{
					yield return CoEnterAdventureFromSave(station2, saveData.AdventureState);
				}
				else if (gameRun.CurrentStation is TradeStation station3)
				{
					yield return CoEnterAdventureFromSave(station3, saveData.AdventureState);
				}
			}
		}
		PlatformHandler.SetGameRunInfo(gameRun, Modding);
		yield return UiManager.HideLoading().ToCoroutine();
	}

	private void ShowMainMenu()
	{
		if (!_currentSaveIndex.HasValue)
		{
			UiManager.Show<EntryPanel>();
			UiManager.Show<MainMenuPanel>();
			UiManager.GetPanel<MainMenuPanel>().ChangeToLogo();
		}
		else
		{
			UiManager.Show<MainMenuPanel>();
			UiManager.GetPanel<MainMenuPanel>().ChangeToMain(3.5f);
		}
		PlatformHandler.SetMainMenuInfo(MainMenuStatus.Idle);
	}

	public static IEnumerator BattleFlow(EnemyGroup enemyGroup)
	{
		GameRunController gameRun = Singleton<GameMaster>.Instance.CurrentGameRun;
		if (gameRun == null)
		{
			throw new InvalidOperationException("Not in game-run");
		}
		gameRun.EnterBattle(enemyGroup);
		BattleController battle = gameRun.Battle;
		UiManager.EnterBattle(battle);
		BattleHintPanel hintPanel = UiManager.GetPanel<BattleHintPanel>();
		if (!Singleton<GameMaster>.Instance.CurrentProfile.HintStatus.BattleHintShown)
		{
			hintPanel.Show();
			Singleton<GameMaster>.Instance.CurrentProfile.HintStatus.BattleHintShown = true;
			Singleton<GameMaster>.Instance.SaveProfile();
		}
		Singleton<GameDirector>.Instance.EnterBattle(battle);
		yield return gameRun.Battle.Flow();
		BattleStats battleStats = gameRun.LeaveBattle(enemyGroup);
		UiManager.LeaveBattle();
		Singleton<GameDirector>.Instance.LeaveBattle(battle);
		if (hintPanel.IsVisible)
		{
			hintPanel.Hide();
		}
		if (gameRun.Status == GameRunStatus.Failure)
		{
			yield break;
		}
		if (enemyGroup.EnemyType == EnemyType.Boss)
		{
			Stage currentStage = gameRun.CurrentStage;
			if (!(currentStage is FinalStage) && (!(currentStage is WindGodLake) || gameRun.CanEnterTrueEnding()))
			{
				AudioManager.WinBoss();
			}
			if (gameRun.IsAutoSeed && gameRun.JadeBoxes.Empty())
			{
				UnlockAchievement(enemyGroup.Id);
				if (battleStats.TotalRounds <= 1)
				{
					UnlockAchievement(AchievementKey.FirstTurn);
				}
				if (!battleStats.PlayerDamaged)
				{
					UnlockAchievement(AchievementKey.PerfectBoss);
				}
			}
		}
		else
		{
			AudioManager.WinBattle();
		}
		if (gameRun.IsAutoSeed && gameRun.JadeBoxes.Empty())
		{
			if (gameRun.Player.Hp == 1)
			{
				UnlockAchievement(AchievementKey.OneHp);
			}
			if (battleStats.RemainCardCount <= 3)
			{
				UnlockAchievement(AchievementKey.LowCardsBattle);
			}
		}
	}

	private static IEnumerator AdventureFlow(Station station)
	{
		Adventure adventure;
		if (!(station is IAdventureStation adventureStation))
		{
			if (!(station is EntryStation entryStation))
			{
				if (!(station is BattleAdvTestStation battleAdvTestStation))
				{
					throw new InvalidOperationException("[GameMaster] Cannot run adventure from " + station.GetType().Name);
				}
				adventure = battleAdvTestStation.Adventure;
			}
			else
			{
				adventure = entryStation.DebutAdventure;
			}
		}
		else
		{
			adventure = adventureStation.Adventure;
		}
		Adventure adventure2 = adventure;
		DialogStorage storage = new DialogStorage();
		adventure2.SetStorage(storage);
		RuntimeCommandHandler runtimeCommandHandler = RuntimeCommandHandler.Create(adventure2);
		if (ExtraAdventureHandlers.TryGetValue(adventure2.GetType(), out var handlers))
		{
			foreach (IAdventureHandler item in handlers)
			{
				runtimeCommandHandler = RuntimeCommandHandler.Merge(runtimeCommandHandler, RuntimeCommandHandler.Create(item));
				item.EnterAdventure(adventure2);
			}
		}
		yield return UiManager.GetPanel<VnPanel>().RunDialog("Adventure/" + adventure2.DialogName, storage, adventure2.GameRun.DialogLibrary, runtimeCommandHandler, null, adventure2);
		if (handlers != null)
		{
			foreach (IAdventureHandler item2 in handlers)
			{
				item2.LeaveAdventure(adventure2);
			}
		}
		if (station.Type == StationType.Adventure && !(adventure2 is FakeAdventure))
		{
			Type type = adventure2.GetType();
			station.Stage.AdventureHistory.Add(type);
			station.GameRun.AdventureHistory.Add(type);
		}
		station.Finish();
	}

	private static IEnumerator AdventureRestoreFlow(Station station, AdventureSaveData saveData)
	{
		Adventure adventure;
		if (!(station is IAdventureStation adventureStation))
		{
			if (!(station is EntryStation entryStation))
			{
				throw new InvalidOperationException("[GameMaster] Cannot restore adventure from " + station.GetType().Name);
			}
			adventure = entryStation.DebutAdventure;
		}
		else
		{
			adventure = adventureStation.Adventure;
		}
		Adventure adventure2 = adventure;
		if (adventure2 == null)
		{
			station.Finish();
			yield break;
		}
		DialogStorage storage = DialogStorage.Restore(saveData.StorageYaml);
		adventure2.RestoreStorage(storage);
		RuntimeCommandHandler runtimeCommandHandler = RuntimeCommandHandler.Create(adventure2);
		if (ExtraAdventureHandlers.TryGetValue(adventure2.GetType(), out var handlers))
		{
			foreach (IAdventureHandler item in handlers)
			{
				runtimeCommandHandler = RuntimeCommandHandler.Merge(runtimeCommandHandler, RuntimeCommandHandler.Create(item));
				item.EnterAdventure(adventure2);
			}
		}
		yield return UiManager.GetPanel<VnPanel>().RestoreAdventure("Adventure/" + adventure2.DialogName, adventure2, saveData, storage, adventure2.GameRun.DialogLibrary, runtimeCommandHandler);
		if (handlers != null)
		{
			foreach (IAdventureHandler item2 in handlers)
			{
				item2.LeaveAdventure(adventure2);
			}
		}
		if (station.Type == StationType.Adventure && !(adventure2 is FakeAdventure))
		{
			Type type = adventure2.GetType();
			station.Stage.AdventureHistory.Add(type);
			station.GameRun.AdventureHistory.Add(type);
		}
		station.Finish();
	}

	private static async UniTask LoadSharedUiTo(IList<Type> ui)
	{
		await LoadShared<SettingPanel>();
		await LoadShared<TooltipsLayer>(show: true);
		await LoadShared<VnPanel>(show: true);
		await LoadShared<SpellPanel>(show: true);
		await LoadShared<CardDetailPanel>();
		await LoadShared<GameResultPanel>();
		UniTask LoadShared<T>(bool show = false) where T : UiPanelBase
		{
			ui.Add(typeof(T));
			return UiManager.LoadPanelAsync<T>(show);
		}
	}

	private static async UniTask LoadMainMenuUiAsync()
	{
		UiManager.ClearActionHandler();
		await UniTask.WhenAll(new List<UniTask>
		{
			Load<MainMenuPanel>(),
			Load<EntryPanel>(),
			Load<StartGamePanel>(),
			Load<MuseumPanel>(show: false, PlatformPresentationSettings.isActualSwitchRuntime),
			Load<LicensesPanel>(),
			Load<ProfilePanel>(),
			Load<MusicRoomPanel>(),
			Load<ComplexRulesPanel>(),
			Load<HistoryPanel>(),
			Load<CreditsPanel>()
		});
		await LoadSharedUiTo(MainMenuUiList);
		UiManager.PushActionHandler(new MainMenuInputActionHandler());
		static async UniTask Load<T>(bool show = false, bool fakeLoad = false) where T : UiPanelBase
		{
			MainMenuUiList.Add(typeof(T));
			if (!fakeLoad)
			{
				await UiManager.LoadPanelAsync<T>("MainMenu", show);
			}
		}
	}

	private static void UnloadMainMenuUi()
	{
		foreach (Type mainMenuUi in MainMenuUiList)
		{
			UiManager.UnloadPanel(mainMenuUi);
		}
		MainMenuUiList.Clear();
		UiManager.UnloadUnusedAssets();
	}

	private static async UniTask CoLoadGameRunUi()
	{
		UiManager.ClearActionHandler();
		await Load<UnitStatusHud>(show: true);
		await Load<UltimateSkillPanel>(show: true);
		await Load<RewardPanel>();
		await Load<SystemBoard>(show: true);
		await Load<BattleManaPanel>();
		await Load<PlayBoard>();
		await Load<ExhibitInfoPanel>();
		await Load<ShopPanel>();
		await Load<GapOptionsPanel>();
		await Load<BackgroundPanel>();
		await Load<PopupHud>(show: true);
		await Load<NazrinDetectPanel>();
		await Load<BossExhibitPanel>();
		await Load<BattleNotifier>(show: true);
		await Load<ShowCardsPanel>();
		await Load<SelectCardPanel>();
		await Load<SelectBaseManaPanel>();
		await Load<GameRunVisualPanel>(show: true);
		await Load<MapPanel>();
		await Load<SelectDebugPanel>();
		await Load<BattleHintPanel>();
		await Load<HintPanel>();
		await Load<DebugBattleLogPanel>();
		await LoadSharedUiTo(GameRunUiList);
		UiManager.PushActionHandler(new GameRunInputActionHandler());
		static UniTask Load<T>(bool show = false) where T : UiPanelBase
		{
			GameRunUiList.Add(typeof(T));
			return UiManager.LoadPanelAsync<T>("GameRun", show);
		}
	}

	private static void UnloadGameRunUi()
	{
		foreach (Type gameRunUi in GameRunUiList)
		{
			UiManager.UnloadPanel(gameRunUi);
		}
		GameRunUiList.Clear();
		UiManager.UnloadUnusedAssets();
	}

	public static void RegisterExtraAdventureHandlers(Type adventureType, IAdventureHandler handlerInstance)
	{
		if (!ExtraAdventureHandlers.TryGetValue(adventureType, out var value))
		{
			value = new List<IAdventureHandler>();
			ExtraAdventureHandlers.Add(adventureType, value);
		}
		value.Add(handlerInstance);
	}

	public static void RegisterExtraAdventureHandlers<TAdventure>(IAdventureHandler handlerInstance) where TAdventure : Adventure
	{
		RegisterExtraAdventureHandlers(typeof(TAdventure), handlerInstance);
	}

	public static void UnregisterExtraAdventureHandlers(Type adventureType, IAdventureHandler handlerInstance)
	{
		if (ExtraAdventureHandlers.TryGetValue(adventureType, out var value))
		{
			value.Remove(handlerInstance);
		}
	}

	public static void UnregisterExtraAdventureHandlers<TAdventure>(IAdventureHandler handlerInstance) where TAdventure : Adventure
	{
		UnregisterExtraAdventureHandlers(typeof(TAdventure), handlerInstance);
	}

	public static bool OnWantsToQuit()
	{
		if (_quitConfirmed)
		{
			return true;
		}
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "QuitGame",
			Buttons = DialogButtons.ConfirmCancel,
			OnConfirm = () =>
			{
				_quitConfirmed = true;
				Application.Quit();
			}
		});
		return false;
	}

	public static void QuitGame()
	{
		_quitConfirmed = true;
		Application.Quit();
	}

	private static void SetTurboLevel(int level)
	{
		TimeScaleController.Set(Mathf.Clamp(level, 1, 4));
	}

	public static void DebugGainExhibit(Exhibit exhibit)
	{
		GameRunController currentGameRun = Singleton<GameMaster>.Instance.CurrentGameRun;
		if (currentGameRun != null)
		{
			Type type = exhibit.GetType();
			currentGameRun.ExhibitPool.Remove(type);
			currentGameRun.ShiningExhibitPool.Remove(type);
			Singleton<GameMaster>.Instance.StartCoroutine(currentGameRun.GainExhibitRunner(exhibit, triggerVisual: true, new VisualSourceData
			{
				SourceType = VisualSourceType.Debug
			}));
		}
	}

	public static void InitializePlayerPrefs(Texture2D cursorTexture)
	{
		CursorTexture = cursorTexture;
		if (PlayerPrefs.HasKey("UseLbolCursor"))
		{
			SetCursor(PlayerPrefs.GetInt("UseLbolCursor") != 0);
		}
		else
		{
			SetCursor(isOn: true);
		}
		if (!PlayerPrefs.HasKey("IsAnimatingEnvironmentEnabled"))
		{
			PlayerPrefs.SetInt("IsAnimatingEnvironmentEnabled", 1);
		}
		_isAnimatingEnvironmentEnabled = PlayerPrefs.GetInt("IsAnimatingEnvironmentEnabled") != 0;
		if (PlayerPrefs.HasKey("VsyncCount"))
		{
			QualitySettings.vSyncCount = PlayerPrefs.GetInt("VsyncCount");
		}
		if (PlayerPrefs.HasKey("TargetFrameRate"))
		{
			Application.targetFrameRate = PlayerPrefs.GetInt("TargetFrameRate");
		}
	}

	public static void SetCursor(bool isOn)
	{
		if (isOn)
		{
			Cursor.SetCursor(CursorTexture, CursorHotpot, CursorMode.Auto);
		}
		else
		{
			Cursor.SetCursor(null, Vector2.zero, CursorMode.Auto);
		}
		UseLbolCursor = isOn;
		PlayerPrefs.SetInt("UseLbolCursor", isOn ? 1 : 0);
	}
}
