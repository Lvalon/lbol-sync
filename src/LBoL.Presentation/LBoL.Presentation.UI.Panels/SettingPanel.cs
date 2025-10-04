using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.SaveData;
using LBoL.Presentation.I10N;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SettingPanel : UiPanel<SettingsPanelType>, IInputActionHandler
{
	[Header("综合")]
	[SerializeField]
	private List<CanvasGroup> tabs;

	[SerializeField]
	private ToggleGroup tabGroup;

	[SerializeField]
	private GameObject mainMenuGroup;

	[SerializeField]
	private GameObject inGameGroup;

	[SerializeField]
	private Button reenterStationButton;

	[SerializeField]
	private Button backgroundHideButton;

	[Header("主设置")]
	[SerializeField]
	private DropdownWidget displayDropdown;

	[SerializeField]
	private DropdownWidget resolutionDropdown;

	[SerializeField]
	private DropdownWidget frameRateDropdown;

	[SerializeField]
	private SwitchWidget fullScreenSwitch;

	[SerializeField]
	private CanvasGroup animatingEnvironmentEnabledParent;

	[SerializeField]
	private SwitchWidget animatingEnvironmentEnabledSwitch;

	[SerializeField]
	private GameObject localeGroup;

	[SerializeField]
	private DropdownWidget localeDropdown;

	[Header("音频")]
	[SerializeField]
	private Slider masterVolumeSlider;

	[SerializeField]
	private TextMeshProUGUI masterVolumeText;

	[SerializeField]
	private Slider bgmVolumeSlider;

	[SerializeField]
	private TextMeshProUGUI bgmVolumeText;

	[SerializeField]
	private Slider uiVolumeSlider;

	[SerializeField]
	private TextMeshProUGUI uiVolumeText;

	[SerializeField]
	private Slider sfxVolumeSlider;

	[SerializeField]
	private TextMeshProUGUI sfxVolumeText;

	[SerializeField]
	private SwitchWidget backgroundMuteToggle;

	[Header("偏好")]
	[SerializeField]
	private GameObject turboModeParent;

	[SerializeField]
	private SwitchWidget turboModeSwitch;

	[SerializeField]
	private GameObject keywordParent;

	[SerializeField]
	private SwitchWidget keywordSwitch;

	[SerializeField]
	private GameObject showIllustratorParent;

	[SerializeField]
	private SwitchWidget showIllustratorSwitch;

	[SerializeField]
	private GameObject tooltipSizeParent;

	[SerializeField]
	private SwitchWidget tooltipSizeSwitch;

	[SerializeField]
	private GameObject tooltipWideParent;

	[SerializeField]
	private SwitchWidget tooltipWideSwitch;

	[SerializeField]
	private GameObject rightClickCancelParent;

	[SerializeField]
	private SwitchWidget rightClickCancelSwitch;

	[SerializeField]
	private GameObject loopOrderSizeParent;

	[SerializeField]
	private SwitchWidget loopOrderSizeSwitch;

	[SerializeField]
	private GameObject singleEnemyAutoSelectParent;

	[SerializeField]
	private SwitchWidget singleEnemyAutoSelectSwitch;

	[SerializeField]
	private GameObject quickPlayLevelParent;

	[SerializeField]
	private TMP_Dropdown quickPlayLevelDropdown;

	[SerializeField]
	private GameObject showXCostWarningParent;

	[SerializeField]
	private SwitchWidget showXCostWarningSwitch;

	[SerializeField]
	private GameObject showShortcutParent;

	[SerializeField]
	private SwitchWidget showShortcutSwitch;

	[SerializeField]
	private GameObject showCardOrderParent;

	[SerializeField]
	private SwitchWidget showCardOrderSwitch;

	[SerializeField]
	private GameObject showReloadParent;

	[SerializeField]
	private SwitchWidget showReloadSwitch;

	[SerializeField]
	private GameObject shakeParent;

	[SerializeField]
	private SwitchWidget shakeSwitch;

	[SerializeField]
	private GameObject costMoreLeftParent;

	[SerializeField]
	private SwitchWidget costMoreLeftSwitch;

	[SerializeField]
	private GameObject cursorParent;

	[SerializeField]
	private SwitchWidget cursorSwitch;

	[SerializeField]
	private GameObject hintLevelParent;

	[SerializeField]
	private TMP_Dropdown hintLevelDropdown;

	[SerializeField]
	private GameObject resetHintParent;

	[Header("按键")]
	[SerializeField]
	private RectTransform keyMappingParent;

	[SerializeField]
	private ActionMappingRow actionMappingRowTemplate;

	[SerializeField]
	private GameObject rebindRoot;

	[SerializeField]
	private TextMeshProUGUI rebindMessage;

	[SerializeField]
	private GameObject enableKeyboardParent;

	[SerializeField]
	private SwitchWidget enableKeyboardSwitch;

	[SerializeField]
	private GameObject enableGamepadParent;

	[SerializeField]
	private SwitchWidget enableGamepadSwitch;

	[SerializeField]
	private CanvasGroup keyBindingsGroup;

	private CanvasGroup _canvasGroup;

	private IReadOnlyList<FrameSetting> _frameSettings;

	private IReadOnlyList<Vector2Int> _resolutions;

	private readonly List<DisplayInfo> _displayInfos = new List<DisplayInfo>();

	private SimpleTooltipSource _animatingEnvironmentTooltipSource;

	private const float RecommendMaster = 50f;

	private const float RecommendMusic = 50f;

	private const float RecommendUi = 100f;

	private const float RecommendSfx = 100f;

	private bool sfxPlaying;

	private float sfxTimer;

	private bool uiPlaying;

	private float uiTimer;

	private int _tabIndex;

	private const float TweenTime = 0.3f;

	private const float TweenMoveX = 1600f;

	public override PanelLayer Layer => PanelLayer.Top;

	private void ResetMainSettings()
	{
		Screen.GetDisplayLayout(_displayInfos);
		displayDropdown.dropdown.ClearOptions();
		displayDropdown.dropdown.AddOptions((from di in _displayInfos.WithIndices()
			select $"{di.index}. {di.elem.name}").ToList());
		int valueWithoutNotify = _displayInfos.IndexOf(Screen.mainWindowDisplayInfo);
		displayDropdown.dropdown.SetValueWithoutNotify(valueWithoutNotify);
		_resolutions = ResolutionHelper.GetAvailableResolutions();
		resolutionDropdown.dropdown.ClearOptions();
		resolutionDropdown.dropdown.AddOptions(_resolutions.Select((Vector2Int res) => $"{res.x} x {res.y}").ToList());
		int num = _resolutions.IndexOf(new Vector2Int(Screen.width, Screen.height));
		if (num < 0)
		{
			Debug.LogError($"Current resolution ({Screen.width}x{Screen.height}) not in resolutions");
			num = 0;
		}
		resolutionDropdown.dropdown.SetValueWithoutNotify(num);
		_frameSettings = ResolutionHelper.GetAvailableFrameSettings();
		frameRateDropdown.dropdown.ClearOptions();
		frameRateDropdown.dropdown.AddOptions(Enumerable.Select(_frameSettings, ResolutionHelper.LocalizeTextForFrameSetting).ToList());
		FrameSetting elem = _frameSettings.FirstOrDefault((FrameSetting set) => set.Equals(new FrameSetting(QualitySettings.vSyncCount, Application.targetFrameRate)));
		int valueWithoutNotify2 = _frameSettings.IndexOf(elem);
		frameRateDropdown.dropdown.SetValueWithoutNotify(valueWithoutNotify2);
		fullScreenSwitch.SetValueWithoutNotifier(Screen.fullScreen);
		cursorSwitch.SetValueWithoutNotifier(GameMaster.UseLbolCursor);
		cursorSwitch.AddListener(UI_Cursor);
	}

	private void ResetAudioSettings()
	{
		masterVolumeSlider.SetValueWithoutNotify(AudioManager.MasterVolume);
		masterVolumeText.text = (AudioManager.MasterVolume * 100f).RoundToInt() + "%";
		bgmVolumeSlider.SetValueWithoutNotify(AudioManager.BgmVolume);
		bgmVolumeText.text = (AudioManager.BgmVolume * 100f).RoundToInt() + "%";
		uiVolumeSlider.SetValueWithoutNotify(AudioManager.UiVolume);
		uiVolumeText.text = (AudioManager.UiVolume * 100f).RoundToInt() + "%";
		sfxVolumeSlider.SetValueWithoutNotify(AudioManager.SfxVolume);
		sfxVolumeText.text = (AudioManager.SfxVolume * 100f).RoundToInt() + "%";
		backgroundMuteToggle.SetValueWithoutNotifier(AudioManager.IsBackgroundMute);
	}

	private void ResetPreferenceSettings()
	{
		turboModeSwitch.SetValueWithoutNotifier(GameMaster.IsTurboMode);
		turboModeSwitch.AddListener(UI_IsTurboMode);
		keywordSwitch.SetValueWithoutNotifier(GameMaster.ShowVerboseKeywords);
		keywordSwitch.AddListener(UI_ShowVerboseKeywords);
		showIllustratorSwitch.SetValueWithoutNotifier(GameMaster.ShowIllustrator);
		showIllustratorSwitch.AddListener(UI_ShowIllustrator);
		tooltipSizeSwitch.SetValueWithoutNotifier(GameMaster.IsLargeTooltips);
		tooltipSizeSwitch.AddListener(UI_IsLargeTooltips);
		tooltipWideSwitch.SetValueWithoutNotifier(GameMaster.PreferWideTooltips);
		tooltipWideSwitch.AddListener(UI_PreferWideTooltips);
		rightClickCancelSwitch.SetValueWithoutNotifier(GameMaster.RightClickCancel);
		rightClickCancelSwitch.AddListener(UI_RightClickCancel);
		loopOrderSizeSwitch.SetValueWithoutNotifier(GameMaster.IsLoopOrder);
		loopOrderSizeSwitch.AddListener(UI_IsLoopOrder);
		animatingEnvironmentEnabledSwitch.SetValueWithoutNotifier(GameMaster.IsAnimatingEnvironmentEnabled);
		animatingEnvironmentEnabledSwitch.AddListener(UI_IsAnimatingEnvironmentEnabled);
		singleEnemyAutoSelectSwitch.SetValueWithoutNotifier(GameMaster.SingleEnemyAutoSelect);
		singleEnemyAutoSelectSwitch.AddListener(UI_SingleEnemyAutoSelect);
		showXCostWarningSwitch.SetValueWithoutNotifier(GameMaster.ShowXCostEmptyUseWarning);
		showXCostWarningSwitch.AddListener(UI_ShowXCostEmptyUseWarning);
		showShortcutSwitch.SetValueWithoutNotifier(GameMaster.ShowShortcut);
		showShortcutSwitch.AddListener(UI_ShowShortcut);
		showCardOrderSwitch.SetValueWithoutNotifier(GameMaster.ShowCardOrder);
		showCardOrderSwitch.AddListener(UI_ShowCardOrder);
		showReloadSwitch.SetValueWithoutNotifier(GameMaster.ShowReload);
		showReloadSwitch.AddListener(UI_ShowReload);
		shakeSwitch.SetValueWithoutNotifier(GameMaster.Shake);
		shakeSwitch.AddListener(UI_Shake);
		costMoreLeftSwitch.SetValueWithoutNotifier(GameMaster.CostMoreLeft);
		costMoreLeftSwitch.AddListener(UI_CostMoreLeft);
		int hintLevel = (int)GameMaster.HintLevel;
		if (hintLevel >= 0 && hintLevel < 3)
		{
			hintLevelDropdown.SetValueWithoutNotify(hintLevel);
		}
		else
		{
			Debug.Log($"Invalid hint level: {GameMaster.HintLevel}");
		}
		hintLevel = (int)GameMaster.QuickPlayLevel;
		if (hintLevel >= 0 && hintLevel < 3)
		{
			quickPlayLevelDropdown.SetValueWithoutNotify(hintLevel);
		}
		else
		{
			Debug.Log($"Invalid quick play level: {GameMaster.QuickPlayLevel}");
		}
	}

	private void ResetKeyBindings()
	{
		keyMappingParent.DestroyChildren();
		float num = 0f;
		foreach (ActionMapping actionMapping in UiManager.EnumerateRebindableActions())
		{
			InputAction action = actionMapping.InputAction;
			ActionMappingRow row = UnityEngine.Object.Instantiate(actionMappingRowTemplate, keyMappingParent);
			row.gameObject.SetActive(value: true);
			row.SetMapping(actionMapping);
			row.ButtonClicked += () =>
			{
				int keyboardIndex = action.GetBindingIndex(InputBinding.MaskByGroup("Keyboard&Mouse"));
				if (keyboardIndex < 0)
				{
					Debug.LogError($"Cannot rebind keyboard for {action}");
				}
				else
				{
					rebindRoot.gameObject.SetActive(value: true);
					rebindMessage.text = "Setting.Actions.RebindMessage".LocalizeFormat(("Setting.Actions." + actionMapping.Id).Localize());
					action.Disable();
					action.PerformInteractiveRebinding(keyboardIndex).WithCancelingThrough("<Keyboard>/escape").WithControlsExcluding("Mouse")
						.OnCancel((InputActionRebindingExtensions.RebindingOperation _) =>
						{
							rebindRoot.gameObject.SetActive(value: false);
							action.Enable();
						})
						.OnComplete((InputActionRebindingExtensions.RebindingOperation _) =>
						{
							rebindRoot.gameObject.SetActive(value: false);
							row.Refresh();
							action.Enable();
							InputBinding inputBinding = action.bindings[keyboardIndex];
							GameMaster.SaveKeyboardBindings(actionMapping.Id, inputBinding.overridePath);
						})
						.Start();
				}
			};
			RectTransform rectTransform = (RectTransform)row.transform;
			rectTransform.anchoredPosition = new Vector2(0f, 0f - num);
			num += rectTransform.sizeDelta.y;
		}
		keyMappingParent.sizeDelta = new Vector2(keyMappingParent.sizeDelta.x, num);
		enableKeyboardSwitch.SetValueWithoutNotifier(GameMaster.EnableKeyboard);
		enableGamepadSwitch.SetValueWithoutNotifier(InputDeviceManager.GamepadEnabled);
		keyBindingsGroup.interactable = GameMaster.EnableKeyboard;
	}

	private void ResetLocaleDropdown()
	{
		localeDropdown.dropdown.ClearOptions();
		localeDropdown.dropdown.AddOptions(LocaleSettingItem.All.Select((LocaleSettingItem l) => l.Name).ToList());
		localeDropdown.dropdown.SetValueWithoutNotify(LocaleSettingItem.All.FindIndexOf((LocaleSettingItem l) => l.Locale == Localization.CurrentLocale));
	}

	protected override void OnShowing(SettingsPanelType payload)
	{
		ResetMainSettings();
		ResetAudioSettings();
		ResetPreferenceSettings();
		ResetKeyBindings();
		ResetLocaleDropdown();
		switch (payload)
		{
		case SettingsPanelType.MainMenu:
			mainMenuGroup.SetActive(value: true);
			inGameGroup.SetActive(value: false);
			animatingEnvironmentEnabledSwitch.IsLocked = false;
			animatingEnvironmentEnabledParent.alpha = 1f;
			_animatingEnvironmentTooltipSource.SetWithGeneralKey("Setting.AnimatingEnvironment", "Setting.AnimatingEnvironmentDescription");
			break;
		case SettingsPanelType.InGame:
			mainMenuGroup.SetActive(value: false);
			inGameGroup.SetActive(value: true);
			animatingEnvironmentEnabledSwitch.IsLocked = true;
			animatingEnvironmentEnabledParent.alpha = 0.3f;
			_animatingEnvironmentTooltipSource.SetWithGeneralKey("Setting.AnimatingEnvironment", "Setting.AnimatingEnvironmentDescriptionLocked");
			break;
		default:
			throw new ArgumentOutOfRangeException("payload", payload, null);
		}
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnShown()
	{
		base.OnShown();
		backgroundHideButton.interactable = true;
	}

	protected override void OnHiding()
	{
		backgroundHideButton.interactable = false;
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		if (DropdownWidget.CurrentActiveDropdown != null)
		{
			DropdownWidget.CurrentActiveDropdown.dropdown.Hide();
		}
		else if (!rebindRoot.activeSelf)
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				AudioManager.Button(1);
			}
			Hide();
		}
	}

	public void UI_SetDisplay(int displayIndex)
	{
		List<DisplayInfo> list = new List<DisplayInfo>();
		Screen.GetDisplayLayout(list);
		if (displayIndex != list.IndexOf(Screen.mainWindowDisplayInfo) && displayIndex < list.Count)
		{
			DisplayInfo display = list[displayIndex];
			Vector2Int position = new Vector2Int
			{
				x = (display.width - Screen.width) / 2,
				y = (display.height - Screen.height) / 2
			};
			Screen.MoveMainWindowTo(in display, position);
		}
	}

	public void UI_SetResolution(int index)
	{
		var (width, height) = _resolutions[index];
		Screen.SetResolution(width, height, Screen.fullScreenMode);
	}

	public void UI_SetFrameRate(int index)
	{
		FrameSetting frameSetting = _frameSettings[index];
		QualitySettings.vSyncCount = frameSetting.VsyncCount;
		Application.targetFrameRate = frameSetting.FrameRateForSetting;
		PlayerPrefs.SetInt("VsyncCount", frameSetting.VsyncCount);
		PlayerPrefs.SetInt("TargetFrameRate", frameSetting.FrameRateForSetting);
	}

	public void UI_SetFullScreenMode()
	{
		Screen.fullScreen = fullScreenSwitch.IsOn;
	}

	public void UI_SetLocale(int index)
	{
		Locale locale = LocaleSettingItem.All[index].Locale;
		if (locale != Localization.CurrentLocale)
		{
			StartCoroutine(CoChangeLocale(locale));
		}
	}

	private IEnumerator CoChangeLocale(Locale locale)
	{
		yield return UiManager.ShowLoading(0.1f).ToCoroutine();
		yield return UniTask.ToCoroutine(() => L10nManager.SetLocaleAsync(locale));
		yield return UiManager.HideLoading(0.1f).ToCoroutine();
	}

	public void UI_SetMasterVolume(float value)
	{
		InternalSetMasterVolume(value);
	}

	private void InternalSetMasterVolume(float value)
	{
		AudioManager.MasterVolume = value;
		float masterVolume = AudioManager.MasterVolume;
		masterVolumeText.text = (masterVolume * 100f).RoundToInt() + "%";
		PlayerPrefs.SetFloat("MasterVolume", masterVolume);
	}

	public void UI_SetBgmVolume(float value)
	{
		InternalSetBgmVolume(value);
	}

	private void InternalSetBgmVolume(float value)
	{
		AudioManager.BgmVolume = value;
		float bgmVolume = AudioManager.BgmVolume;
		bgmVolumeText.text = (bgmVolume * 100f).RoundToInt() + "%";
		PlayerPrefs.SetFloat("BgmVolume", bgmVolume);
	}

	public void UI_SetUiVolume(float value)
	{
		InternalSetUiVolume(value);
	}

	private void InternalSetUiVolume(float value)
	{
		AudioManager.UiVolume = value;
		float uiVolume = AudioManager.UiVolume;
		uiVolumeText.text = (uiVolume * 100f).RoundToInt() + "%";
		PlayerPrefs.SetFloat("UiVolume", uiVolume);
	}

	public void UI_OnPointerDownPlaySampleUi()
	{
		if (!uiPlaying)
		{
			uiPlaying = true;
			uiTimer = 0.5f;
		}
	}

	public void UI_OnPointerUpPlaySampleUi()
	{
		if (uiPlaying)
		{
			uiPlaying = false;
		}
	}

	public void UI_OnPointerDownPlaySampleSfx()
	{
		if (!sfxPlaying)
		{
			sfxPlaying = true;
			sfxTimer = 0.5f;
		}
	}

	public void UI_OnPointerUpPlaySampleSfx()
	{
		if (sfxPlaying)
		{
			sfxPlaying = false;
		}
	}

	public void UI_SetSfxVolume(float value)
	{
		InternalSetSfxVolume(value);
	}

	private void InternalSetSfxVolume(float value)
	{
		AudioManager.SfxVolume = value;
		float sfxVolume = AudioManager.SfxVolume;
		sfxVolumeText.text = (sfxVolume * 100f).RoundToInt() + "%";
		PlayerPrefs.SetFloat("SfxVolume", sfxVolume);
	}

	public void UI_RecommendVolume()
	{
		masterVolumeSlider.value = 0.5f;
		InternalSetMasterVolume(0.5f);
		bgmVolumeSlider.value = 0.5f;
		InternalSetBgmVolume(0.5f);
		uiVolumeSlider.value = 1f;
		InternalSetUiVolume(1f);
		sfxVolumeSlider.value = 1f;
		InternalSetSfxVolume(1f);
	}

	public void UI_SetBackgroundMute()
	{
		AudioManager.IsBackgroundMute = backgroundMuteToggle.IsOn;
	}

	public void UI_IsTurboMode(bool isOn)
	{
		GameMaster.IsTurboMode = isOn;
	}

	public void UI_ShowVerboseKeywords(bool isOn)
	{
		GameMaster.ShowVerboseKeywords = isOn;
	}

	public void UI_ShowIllustrator(bool isOn)
	{
		GameMaster.ShowIllustrator = isOn;
	}

	public void UI_IsLargeTooltips(bool isOn)
	{
		GameMaster.IsLargeTooltips = isOn;
		UiManager.GetPanel<TooltipsLayer>().Refresh();
		IntentionWidget[] array = UnityEngine.Object.FindObjectsByType<IntentionWidget>(FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].IsLargeTextSize = isOn;
		}
		UnitInfoWidget[] array2 = UnityEngine.Object.FindObjectsByType<UnitInfoWidget>(FindObjectsSortMode.None);
		for (int i = 0; i < array2.Length; i++)
		{
			array2[i].UpdateIntentions();
		}
	}

	public void UI_PreferWideTooltips(bool isOn)
	{
		GameMaster.PreferWideTooltips = isOn;
		UiManager.GetPanel<TooltipsLayer>().Refresh();
	}

	public void UI_RightClickCancel(bool isOn)
	{
		GameMaster.RightClickCancel = isOn;
	}

	public void UI_IsLoopOrder(bool isOn)
	{
		GameMaster.IsLoopOrder = isOn;
		CardWidget[] array = UnityEngine.Object.FindObjectsByType<CardWidget>(FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].RefreshBgTextureForLoopOrder();
		}
	}

	public void UI_IsAnimatingEnvironmentEnabled(bool isOn)
	{
		GameMaster.IsAnimatingEnvironmentEnabled = isOn;
	}

	public void UI_SingleEnemyAutoSelect(bool isOn)
	{
		GameMaster.SingleEnemyAutoSelect = isOn;
	}

	public void UI_ShowXCostEmptyUseWarning(bool isOn)
	{
		GameMaster.ShowXCostEmptyUseWarning = isOn;
	}

	public void UI_ShowShortcut(bool isOn)
	{
		GameMaster.ShowShortcut = isOn;
		HandCard[] array = UnityEngine.Object.FindObjectsByType<HandCard>(FindObjectsSortMode.None);
		for (int i = 0; i < array.Length; i++)
		{
			array[i].ShowShortcut = isOn;
		}
	}

	public void UI_ShowCardOrder(bool isOn)
	{
		GameMaster.ShowCardOrder = isOn;
	}

	public void UI_ShowReload(bool isOn)
	{
		GameMaster.ShowReload = isOn;
	}

	public void UI_Shake(bool isOn)
	{
		GameMaster.Shake = isOn;
	}

	public void UI_CostMoreLeft(bool isOn)
	{
		GameMaster.CostMoreLeft = isOn;
		HandCard[] array = UnityEngine.Object.FindObjectsByType<HandCard>(FindObjectsSortMode.None);
		foreach (HandCard obj in array)
		{
			obj.CostMoreLeft = obj.ShouldShowLeftCost;
		}
	}

	public void UI_Cursor(bool isOn)
	{
		GameMaster.SetCursor(isOn);
	}

	public void UI_ChangeHintLevel(int index)
	{
		GameMaster.HintLevel = (HintLevel)index;
	}

	public void UI_ChangeQuickPlayLevel(int index)
	{
		GameMaster.QuickPlayLevel = (QuickPlayLevel)index;
	}

	public void UI_ResetHint()
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "ResetHintWarning",
			Buttons = DialogButtons.ConfirmCancel,
			OnConfirm = () =>
			{
				GameMaster.ResetHints();
			}
		});
	}

	public void UI_ResetDefaultKeyBindingds()
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "ResetKeyBindingsWarning",
			Buttons = DialogButtons.ConfirmCancel,
			Icon = MessageIcon.Warning,
			OnConfirm = () =>
			{
				GameMaster.ClearKeyboardBindings();
				ResetKeyBindings();
			}
		});
	}

	public void UI_Hide()
	{
		Hide();
	}

	public void UI_RestartBattle()
	{
		try
		{
			GameMaster.RequestReenterStation();
			Hide();
		}
		catch (Exception message)
		{
			UiManager.GetDialog<MessageDialog>().Show(new MessageContent
			{
				TextKey = "CannotReenterStation",
				Icon = MessageIcon.Error,
				Buttons = DialogButtons.Confirm
			});
			Debug.LogError(message);
		}
	}

	public void UI_LeaveGameRun()
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "ReturnToMainMenu",
			SubTextKey = "UnsavedWarning",
			Buttons = DialogButtons.ConfirmCancel,
			OnConfirm = GameMaster.LeaveGameRun
		});
	}

	public void UI_Quit()
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "QuitGame",
			SubTextKey = "UnsavedWarning",
			Buttons = DialogButtons.ConfirmCancel,
			OnConfirm = GameMaster.QuitGame
		});
	}

	private void Update()
	{
		if (sfxPlaying)
		{
			sfxTimer -= Time.unscaledDeltaTime;
			if (sfxTimer < 0f)
			{
				sfxTimer = 0.5f;
				AudioManager.PlaySfx("SakuyaKnifeLaunch");
			}
		}
		if (uiPlaying)
		{
			uiTimer -= Time.unscaledDeltaTime;
			if (uiTimer < 0f)
			{
				uiTimer = 0.5f;
				AudioManager.PlayUi("ButtonClick0");
			}
		}
	}

	private void Awake()
	{
		localeGroup.SetActive(value: true);
		enableKeyboardParent.SetActive(value: false);
		enableGamepadParent.SetActive(value: false);
		for (int i = 0; i < tabs.Count; i++)
		{
			CanvasGroup canvasGroup = tabs[i];
			canvasGroup.gameObject.SetActive(i == 0);
			canvasGroup.alpha = ((i == 0) ? 1 : 0);
		}
		actionMappingRowTemplate.gameObject.SetActive(value: false);
		SimpleTooltipSource.CreateWithGeneralKeyAndArgs(turboModeParent, "Setting.TurboMode", "Setting.TurboModeDescription", GlobalConfig.TurboModeTimeScaleString).WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(keywordParent, "Setting.Keyword", "Setting.KeywordDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(showIllustratorParent, "Setting.Illustrator", "Setting.IllustratorDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(tooltipSizeParent, "Setting.TooltipSize", "Setting.TooltipSizeDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(tooltipWideParent, "Setting.TooltipWide", "Setting.TooltipWideDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(rightClickCancelParent, "Setting.RightClickCancel", "Setting.RightClickCancelDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(loopOrderSizeParent, "Setting.LoopOrder", "Setting.LoopOrderDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(costMoreLeftParent, "Setting.CostMoreLeft", "Setting.CostMoreLeftDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_animatingEnvironmentTooltipSource = SimpleTooltipSource.CreateWithGeneralKey(animatingEnvironmentEnabledParent.gameObject, "Setting.AnimatingEnvironment", "Setting.AnimatingEnvironmentDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(singleEnemyAutoSelectParent, "Setting.QuickPlay", "Setting.QuickPlayDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(quickPlayLevelParent, "Setting.SingleEnemyAutoSelect", "Setting.SingleEnemyAutoSelectDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(showXCostWarningParent, "Setting.XCostWarning", "Setting.XCostWarningDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(showShortcutParent, "Setting.ShowShortcut", "Setting.ShowShortcutDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(showCardOrderParent, "Setting.ShowCardOrder", "Setting.ShowCardOrderDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(showReloadParent, "Setting.ShowReload", "Setting.ShowReloadDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		SimpleTooltipSource.CreateWithGeneralKey(shakeParent, "Setting.Shake", "Setting.ShakeDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override void OnLocaleChanged()
	{
		hintLevelDropdown.options = new List<TMP_Dropdown.OptionData>
		{
			new TMP_Dropdown.OptionData("Setting.Detailed".Localize()),
			new TMP_Dropdown.OptionData("Setting.Brief".Localize()),
			new TMP_Dropdown.OptionData("Setting.DontShow".Localize())
		};
		hintLevelDropdown.RefreshShownValue();
		quickPlayLevelDropdown.options = new List<TMP_Dropdown.OptionData>
		{
			new TMP_Dropdown.OptionData("Setting.Default".Localize()),
			new TMP_Dropdown.OptionData("Setting.DoubleClick".Localize()),
			new TMP_Dropdown.OptionData("Setting.SingleClick".Localize())
		};
		quickPlayLevelDropdown.RefreshShownValue();
		if (_frameSettings != null && _frameSettings.Any())
		{
			foreach (var (index, text) in Enumerable.Select(_frameSettings, ResolutionHelper.LocalizeTextForFrameSetting).ToList().WithIndices())
			{
				if (frameRateDropdown.dropdown.options.TryGetValue(index) != null)
				{
					frameRateDropdown.dropdown.options[index] = new TMP_Dropdown.OptionData(text);
				}
			}
			frameRateDropdown.dropdown.RefreshShownValue();
		}
		if (Singleton<GameMaster>.Instance.CurrentProfile != null)
		{
			int hintLevel = (int)GameMaster.HintLevel;
			if (hintLevel >= 0 && hintLevel < 3)
			{
				hintLevelDropdown.SetValueWithoutNotify(hintLevel);
			}
			else
			{
				Debug.Log($"Invalid hint level: {GameMaster.HintLevel}");
			}
			hintLevel = (int)GameMaster.QuickPlayLevel;
			if (hintLevel >= 0 && hintLevel < 3)
			{
				quickPlayLevelDropdown.SetValueWithoutNotify(hintLevel);
			}
			else
			{
				Debug.Log($"Invalid quick play level: {GameMaster.QuickPlayLevel}");
			}
		}
		ResetLocaleDropdown();
	}

	public void UI_OnTabToggleChanged(Toggle item)
	{
		SwitchToTab(item.name switch
		{
			"Main" => 0, 
			"Preference" => 1, 
			"Key" => 2, 
			_ => -1, 
		});
	}

	private void SwitchToTab(int index)
	{
		if (index != _tabIndex)
		{
			AudioManager.Button();
			AudioManager.PlayUi("Slide");
			float num = 1600f;
			if (index > _tabIndex)
			{
				num = 0f - num;
			}
			CanvasGroup old = tabs[_tabIndex];
			CanvasGroup canvasGroup = tabs[index];
			_tabIndex = index;
			old.DOKill(complete: true);
			canvasGroup.DOKill(complete: true);
			old.interactable = false;
			old.transform.DOLocalMoveX(num, 0.3f).From(0f).SetEase(Ease.OutCubic)
				.SetUpdate(isIndependentUpdate: true);
			old.DOFade(0f, 0.3f).SetEase(Ease.OutCubic).SetUpdate(isIndependentUpdate: true);
			canvasGroup.gameObject.SetActive(value: true);
			canvasGroup.transform.DOLocalMoveX(0f, 0.3f).From(0f - num).SetEase(Ease.OutCubic)
				.SetUpdate(isIndependentUpdate: true);
			canvasGroup.DOFade(1f, 0.3f).SetEase(Ease.OutCubic).SetUpdate(isIndependentUpdate: true)
				.OnComplete(() =>
				{
					old.gameObject.SetActive(value: false);
					old.interactable = true;
					GamepadNavigationManager.RefreshSelection();
				});
		}
	}

	public void SetReenterStationInteractable(bool interactable)
	{
		reenterStationButton.interactable = interactable;
	}

	public void OnGamepadPairButtonActive(float valueStep)
	{
		int num = (int)((float)_tabIndex + valueStep);
		if (num >= 0 && num < tabs.Count)
		{
			tabGroup.GetComponentsInChildren<Toggle>()[num].isOn = true;
		}
	}
}
