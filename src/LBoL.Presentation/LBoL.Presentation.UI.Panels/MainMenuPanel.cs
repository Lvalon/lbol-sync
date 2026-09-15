using System;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Core;
using LBoL.Core.SaveData;
using LBoL.EntityLib.Adventures;
using LBoL.EntityLib.Stages.NormalStages;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class MainMenuPanel : UiPanel
{
	[SerializeField]
	private TextMeshProUGUI versionText;

	[SerializeField]
	private TextMeshProUGUI modText;

	[SerializeField]
	private TextMeshProUGUI profileNameText;

	[SerializeField]
	private TextMeshProUGUI profileLevelText;

	[SerializeField]
	private Image profileHead;

	[SerializeField]
	private Button newGameButton;

	[SerializeField]
	private Button restoreGameButton;

	[SerializeField]
	private Button abandonGameButton;

	[SerializeField]
	private ModListWidget modListWidget;

	[Header("动画组件引用")]
	[SerializeField]
	private Transform mainMenuButtonGroup;

	[SerializeField]
	private Transform subMenuButtonGroup;

	[SerializeField]
	private Image shading1;

	[SerializeField]
	private Image shading2;

	[SerializeField]
	private Image smoke;

	[Header("EarlyAccess")]
	[SerializeField]
	private Button earlyAccessButton;

	[SerializeField]
	private Button earlyAccessReturn;

	[SerializeField]
	private GameObject earlyAccessHint;

	[SerializeField]
	private Button earlyAccessBackButton;

	[SerializeField]
	private Button discordButton;

	private bool _shadingAnimate;

	private bool _isLogoState = true;

	private CanvasGroup _canvasGroup;

	private static bool _needSkipLogo;

	public bool IsEarlyAccessShowing => earlyAccessHint.activeSelf;

	public bool IsMainMenuGroup => mainMenuButtonGroup.gameObject.activeSelf;

	public override PanelLayer Layer => PanelLayer.Bottom;

	private static StartGameData DefaultMode => new StartGameData
	{
		StagesCreateFunc = () => new Stage[4]
		{
			Library.CreateStage<BambooForest>(),
			Library.CreateStage<XuanwuRavine>(),
			Library.CreateStage<WindGodLake>().AsNormalFinal(),
			Library.CreateStage<FinalStage>().AsTrueEndFinal()
		},
		DebutAdventure = typeof(Debut)
	};

	public void Awake()
	{
		_canvasGroup = GetComponent<CanvasGroup>();
		versionText.text = VersionInfo.Current.Version;
		modText.gameObject.SetActive(GameMaster.Modding);
		if (GameMaster.Modding)
		{
			modListWidget.SetText(GameMaster.ModInfos);
		}
		modListWidget.gameObject.SetActive(value: false);
		earlyAccessButton.gameObject.SetActive(value: false);
		earlyAccessReturn.onClick.AddListener(() =>
		{
			UI_SwitchEarlyAccessHint(isOn: false);
		});
		earlyAccessBackButton.onClick.AddListener(() =>
		{
			UI_SwitchEarlyAccessHint(isOn: false);
		});
		earlyAccessButton.onClick.AddListener(() =>
		{
			UI_SwitchEarlyAccessHint(isOn: true);
		});
		earlyAccessHint.SetActive(value: false);
		discordButton.onClick.AddListener(() =>
		{
			Application.OpenURL("https://discord.gg/2KKWzJqWxS");
		});
		RefreshPlatformButtonVisibility();
	}

	private void RefreshPlatformButtonVisibility()
	{
		SetNamedChildActive(mainMenuButtonGroup, "ExitGame", !PlatformPresentationSettings.isSwitchLayout);
	}

	private static void SetNamedChildActive(Transform parent, string name, bool active)
	{
		Transform transform = FindChildRecursive(parent, name);
		if (transform != null)
		{
			transform.gameObject.SetActive(active);
		}
	}

	private static Transform FindChildRecursive(Transform parent, string name)
	{
		if (parent == null)
		{
			return null;
		}
		foreach (Transform item in parent)
		{
			if (item.name == name)
			{
				return item;
			}
			Transform transform2 = FindChildRecursive(item, name);
			if (transform2 != null)
			{
				return transform2;
			}
		}
		return null;
	}

	protected override void OnShowing()
	{
		_canvasGroup.interactable = true;
		RefreshPlatformButtonVisibility();
		RefreshProfile();
	}

	public override void OnLocaleChanged()
	{
		RefreshProfileName();
	}

	public void UI_RestoreGameClicked()
	{
		GameMaster.RestoreGameRun(Singleton<GameMaster>.Instance.GameRunSaveData);
	}

	public void UI_NewGameClicked()
	{
		if (!Singleton<GameMaster>.Instance.CurrentSaveIndex.HasValue)
		{
			UiManager.Show<ProfilePanel>();
		}
		NewGame();
	}

	public void UI_AbandonGameClicked()
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "GameAbandonWarning",
			Icon = MessageIcon.Warning,
			Buttons = DialogButtons.ConfirmCancel,
			OnConfirm = AbandonGame
		});
	}

	protected override void OnShown()
	{
		if (_needSkipLogo)
		{
			SkipLogo();
			StartMenuButtonAnim(0f);
		}
		_needSkipLogo = true;
		StartLoopTweens();
	}

	public void ChangeToLogo()
	{
		if (!_isLogoState)
		{
			GetComponent<Animator>().SetTrigger("EnterLogo");
			_isLogoState = true;
		}
	}

	public void ChangeToMain(float delay = 0f)
	{
		if (_isLogoState)
		{
			StartMenuButtonAnim(delay);
			GetComponent<Animator>().SetTrigger("EnterMain");
			_isLogoState = false;
		}
	}

	public void SkipLogo()
	{
		GetComponent<Animator>().SetTrigger("SkipLogo");
		_isLogoState = false;
	}

	public void StartMenuButtonAnim(float delay, int menuType = 0)
	{
		Transform transform;
		Transform currentGroup;
		if (menuType == 0)
		{
			transform = mainMenuButtonGroup;
			currentGroup = subMenuButtonGroup;
		}
		else
		{
			transform = subMenuButtonGroup;
			currentGroup = mainMenuButtonGroup;
		}
		if (currentGroup.gameObject.activeSelf)
		{
			for (int i = 0; i < currentGroup.childCount; i++)
			{
				currentGroup.GetChild(i).GetComponent<MainMenuButtonWidget>().enabled = false;
			}
			TweenerCore<float, float, FloatOptions> tweenerCore = currentGroup.GetComponent<CanvasGroup>().DOFade(0f, 0.4f).SetUpdate(isIndependentUpdate: true)
				.From(1f)
				.SetAutoKill(autoKillOnCompletion: true);
			tweenerCore.onKill = (TweenCallback)Delegate.Combine(tweenerCore.onKill, (TweenCallback)(() =>
			{
				currentGroup.gameObject.SetActive(value: false);
				for (int j = 0; j < currentGroup.childCount; j++)
				{
					currentGroup.GetChild(j).GetComponent<MainMenuButtonWidget>().enabled = true;
				}
				GamepadNavigationManager.RefreshSelection();
			}));
		}
		transform.GetComponent<CanvasGroup>().alpha = 1f;
		for (int num = 0; num < transform.childCount; num++)
		{
			transform.GetChild(num).DOLocalMoveX(0f, 0.6f).SetEase(Ease.OutCubic)
				.SetUpdate(isIndependentUpdate: true)
				.From(-1100f)
				.SetLink(gameObject)
				.SetDelay(delay + (float)num * 0.1f)
				.OnKill(() =>
				{
				});
		}
		transform.gameObject.SetActive(value: true);
	}

	protected override void OnHiding()
	{
		base.OnHiding();
		_shadingAnimate = false;
	}

	protected override void OnHided()
	{
		KillLoopTweens();
	}

	protected override void OnDestroy()
	{
		KillLoopTweens();
		base.OnDestroy();
	}

	private void KillLoopTweens()
	{
		shading1.DOKill();
		shading1.transform.DOKill();
		shading2.DOKill();
		shading2.transform.DOKill();
		smoke.DOKill();
		smoke.transform.DOKill();
	}

	private void StartLoopTweens()
	{
		if (!(shading1 == null) && !(shading2 == null) && !_shadingAnimate)
		{
			shading1.DOFade(0.6f, 1f).From(0f).SetUpdate(isIndependentUpdate: true);
			shading1.transform.DOLocalMoveX(1024f, 5f).From(0f).SetLoops(-1)
				.SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true);
			shading2.DOFade(0.4f, 1f).From(0f).SetUpdate(isIndependentUpdate: true);
			shading2.transform.DOLocalMoveX(1024f, 4f).From(0f).SetLoops(-1)
				.SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true);
			_shadingAnimate = true;
			smoke.GetComponent<RectTransform>().DOAnchorPosX(-5120f, 100f).From(Vector2.zero)
				.SetLoops(-1)
				.SetEase(Ease.Linear)
				.SetUpdate(isIndependentUpdate: true);
		}
	}

	private void NewGame()
	{
		UiManager.GetPanel<StartGamePanel>().Show(DefaultMode);
	}

	private void AbandonGame()
	{
		GameMaster.RequestAbandonGameRun();
		RefreshProfile();
	}

	public void UI_ShowMuseum()
	{
		_canvasGroup.interactable = false;
		Singleton<GameMaster>.Instance.StartCoroutine(Singleton<GameMaster>.Instance.CoShowMuseum());
	}

	public void UI_Settings()
	{
		UiManager.GetPanel<SettingPanel>().Show(SettingsPanelType.MainMenu);
	}

	public void UI_ShowSubMenu()
	{
		StartMenuButtonAnim(0f, 1);
	}

	public void UI_ShowMainMenu()
	{
		StartMenuButtonAnim(0f);
	}

	public void UI_ShowLicenses()
	{
		UiManager.Show<LicensesPanel>();
	}

	public void UI_ShowMusicRoom()
	{
		UiManager.Show<MusicRoomPanel>();
	}

	public void UI_ShowComplexRules()
	{
		UiManager.Show<ComplexRulesPanel>();
	}

	public void UI_ShowCredits()
	{
		UiManager.Show<CreditsPanel>();
	}

	public void UI_ShowHistory()
	{
		UiManager.Show<HistoryPanel>();
	}

	public void UI_QuitGame()
	{
		UiManager.GetDialog<MessageDialog>().Show(new MessageContent
		{
			TextKey = "QuitGame",
			Buttons = DialogButtons.ConfirmCancel,
			OnConfirm = GameMaster.QuitGame
		});
	}

	public void UI_SwitchEarlyAccessHint(bool isOn)
	{
		earlyAccessHint.SetActive(isOn);
		GamepadNavigationManager.RefreshSelection();
	}

	public void UI_ShowProfilePanel()
	{
		AudioManager.Button();
		UiManager.Show<ProfilePanel>();
	}

	public void RefreshProfile()
	{
		GameRunSaveData gameRunSaveData = Singleton<GameMaster>.Instance.GameRunSaveData;
		bool active = gameRunSaveData != null && gameRunSaveData.Status == GameRunStatus.Running;
		if (gameRunSaveData != null)
		{
			restoreGameButton.gameObject.SetActive(value: true);
			abandonGameButton.gameObject.SetActive(active);
			newGameButton.gameObject.SetActive(value: false);
			profileHead.sprite = UiManager.GetPanel<ProfilePanel>().GetHeadSprite(gameRunSaveData.Player.Name);
		}
		else
		{
			restoreGameButton.gameObject.SetActive(value: false);
			abandonGameButton.gameObject.SetActive(value: false);
			newGameButton.gameObject.SetActive(value: true);
			profileHead.sprite = UiManager.GetPanel<ProfilePanel>().GetHeadSprite(null);
		}
		RefreshProfileName();
	}

	private void RefreshProfileName()
	{
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		profileNameText.text = currentProfile?.Name ?? "";
		profileLevelText.text = "Game.UnlockLevel".Localize() + $"   {ExpHelper.GetLevelForTotalExp(currentProfile?.Exp ?? 0)}";
	}
}
