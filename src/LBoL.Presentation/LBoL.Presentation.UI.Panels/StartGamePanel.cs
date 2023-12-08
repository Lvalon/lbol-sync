using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Dialogs;
using LBoL.Core.Helpers;
using LBoL.Core.SaveData;
using LBoL.Core.Units;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using Yarn;

namespace LBoL.Presentation.UI.Panels;

public class StartGamePanel : UiPanel<StartGameData>, IInputActionHandler
{
	private class TypeCandidate
	{
		public string Name { get; set; }

		public UltimateSkill Us { get; set; }

		public Exhibit Exhibit { get; set; }

		public Card[] Deck { get; set; }
	}

	public enum PuzzleToggleState
	{
		All,
		Part,
		None
	}

	[Header("全局")]
	[SerializeField]
	private CanvasGroup backgroundManaPanel;

	[SerializeField]
	private Transform backgroundRotationRoot;

	[SerializeField]
	private Transform backgroundOuterRing;

	[SerializeField]
	private Transform backgroundInnerRing;

	[SerializeField]
	private Transform backgroundManaGroup;

	[SerializeField]
	private AssociationList<ManaColor, Transform> backgroundManaList;

	[SerializeField]
	private Button returnButton;

	[Header("角色面板")]
	[SerializeField]
	private CanvasGroup characterPanelRoot;

	[SerializeField]
	private CanvasGroup characterPanelTopRoot;

	[SerializeField]
	private CanvasGroup characterPanelBottomRoot;

	[SerializeField]
	private CanvasGroup characterSetupRoot;

	[SerializeField]
	private List<CanvasGroup> characterStandPicList;

	[SerializeField]
	private Image mainStandPicShadow;

	[SerializeField]
	private Image mainStandPic;

	[SerializeField]
	private StartStatusWidget characterStatusWidget;

	[SerializeField]
	private List<StartSetupWidget> characterSetupList;

	[SerializeField]
	private TextMeshProUGUI characterHint;

	[SerializeField]
	private GameObject characterHintRoot;

	[FormerlySerializedAs("deckWidget")]
	[SerializeField]
	private DeckHolder deckHolder;

	[SerializeField]
	private Button deckReturnButton;

	[SerializeField]
	private Button characterLeftButton;

	[SerializeField]
	private Button characterRightButton;

	[SerializeField]
	private SwitchWidget gameModeSwitch;

	[SerializeField]
	private SwitchWidget randomResultSwitch;

	[SerializeField]
	private Button characterConfirmButton;

	[SerializeField]
	private Button reviewCharacterButton;

	[SerializeField]
	private CommonButtonWidget replayOpeningButton;

	[Header("上级角色面板")]
	[SerializeField]
	private CanvasGroup characterSelectPanel;

	[SerializeField]
	private CharacterButtonWidget characterSelectButtonTemplate;

	[Header("难度")]
	[SerializeField]
	private CanvasGroup difficultyPanelRoot;

	[SerializeField]
	private Transform difficultyPanelBg;

	[SerializeField]
	private Transform difficultyPanelRotationBg;

	[SerializeField]
	private Button difficultyLeftButton;

	[SerializeField]
	private Button difficultyRightButton;

	[SerializeField]
	private Button difficultyConfirmButton;

	[SerializeField]
	private DifficultyGroup[] difficultyGroups;

	[SerializeField]
	private List<TextMeshProUGUI> difficultyText;

	[SerializeField]
	private GameObject difficultyHint;

	[Header("资源")]
	[SerializeField]
	private AssociationList<string, Sprite> standPicList;

	[SerializeField]
	private Sprite lockedHeadPic;

	[SerializeField]
	private AssociationList<string, Sprite> headPicList;

	private readonly float[] _standPicScale = new float[5] { 0.75f, 0.85f, 1f, 0.85f, 0.75f };

	private readonly float[] _standPicAlpha = new float[5] { 1f, 1f, 1f, 1f, 1f };

	private readonly float[] _standPicX = new float[5] { -1550f, -800f, 0f, 800f, 1550f };

	private readonly float[] _standPicY = new float[5] { 200f, 200f, 120f, 200f, 200f };

	private static readonly GameDifficulty[] Difficulties = EnumHelper<GameDifficulty>.GetValues();

	private bool _isDifficultyLock;

	private int _playerIndex;

	private PlayerUnit _player;

	private PlayerUnit[] _players;

	private int _selectedType;

	private TypeCandidate _typeCandidate;

	private TypeCandidate[] _typeCandidates;

	private int _difficultyIndex = 1;

	private GameDifficulty _selectedDifficulty;

	private string _seedString;

	private Stage[] _stages;

	private Type _debutAdventure;

	private readonly Dictionary<PlayerUnitConfig, CharacterButtonWidget> _playerButtons = new Dictionary<PlayerUnitConfig, CharacterButtonWidget>();

	private readonly Dictionary<PuzzleFlag, PuzzleToggleWidget> _puzzleToggles = new Dictionary<PuzzleFlag, PuzzleToggleWidget>();

	private readonly Dictionary<JadeBox, JadeBoxToggle> _jadeBoxToggles = new Dictionary<JadeBox, JadeBoxToggle>();

	private SimpleTooltipSource _modeTooltip;

	private SimpleTooltipSource _randomTooltip;

	private SimpleTooltipSource _confirmTooltip;

	private SimpleTooltipSource _puzzleTooltip;

	private SimpleTooltipSource _jadeBoxTooltip;

	private int _currentPanelPhase = 1;

	private float tweenTime = 0.3f;

	private float tweenMoveX = 1000f;

	[Header("难题")]
	[SerializeField]
	private Transform puzzleContent;

	[SerializeField]
	private PuzzleToggleWidget puzzleToggleTemplate;

	[SerializeField]
	private GameObject puzzleHint;

	[SerializeField]
	private GameObject puzzleSelectAllGroup;

	[SerializeField]
	private CommonToggleWidget puzzleSelectAllToggle;

	[Header("游戏种子")]
	[SerializeField]
	private Button seedButton;

	[SerializeField]
	private CanvasGroup seedCanvasGroup;

	[SerializeField]
	private Image seedSetImage;

	[SerializeField]
	private GameObject seedPanelRoot;

	[SerializeField]
	private Button seedConfirmButton;

	[SerializeField]
	private Button seedCancelButton;

	[SerializeField]
	private TMP_InputField seedInputText;

	[SerializeField]
	private TextMeshProUGUI seedTipText;

	[Header("玉匣")]
	[SerializeField]
	private Button jadeBoxButton;

	[SerializeField]
	private Image jadeBoxLockImage;

	[SerializeField]
	private TextMeshProUGUI jadeBoxText;

	[SerializeField]
	private CanvasGroup jadeBoxCanvasGroup;

	[SerializeField]
	private Image jadeBoxSetImage;

	[SerializeField]
	private GameObject jadeBoxPanelRoot;

	[SerializeField]
	private Button jadeBoxReturnButton;

	[SerializeField]
	private RectTransform jadeBoxContent;

	[SerializeField]
	private JadeBoxToggle jadeBoxTemplate;

	[SerializeField]
	private TextMeshProUGUI jadeBoxCount;

	private bool _setSeed;

	[SerializeField]
	private TextMeshProUGUI noClearHint;

	private const float FadeTime = 0.2f;

	private const float CircleTweenTime = 0.3f;

	private const int JadeBoxUnlockLevel = 10;

	private const int MaxJadeBox = 3;

	private PuzzleToggleState ToggleStatus { get; set; }

	private int ActiveJadeBoxCount => _jadeBoxToggles.Values.Count((JadeBoxToggle toggle) => toggle.IsOn);

	private void Awake()
	{
		_modeTooltip = SimpleTooltipSource.CreateWithGeneralKey(gameModeSwitch.gameObject, "StartGame.FreeMode", "StartGame.FreeDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		_randomTooltip = SimpleTooltipSource.CreateWithGeneralKey(randomResultSwitch.gameObject, "StartGame.NotShowRandomResultTitle", "StartGame.NotShowRandomResultDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		_confirmTooltip = SimpleTooltipSource.CreateWithGeneralKey(difficultyConfirmButton.gameObject, "Explain.Title", "StartGame.NoStoryMode").WithPosition(TooltipDirection.Top, TooltipAlignment.Center);
		_puzzleTooltip = SimpleTooltipSource.CreateWithGeneralKey(puzzleHint, "StartGame.Puzzle", "StartGame.PuzzleHint").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		_jadeBoxTooltip = SimpleTooltipSource.CreateWithGeneralKey(jadeBoxButton.gameObject, "Explain.Title", "StartGame.JadeBoxLock").WithPosition(TooltipDirection.Top, TooltipAlignment.Center);
		_players = (from playerUnit in LBoL.Core.Library.GetSelectablePlayers()
			orderby playerUnit.Config.ShowOrder
			select playerUnit).ToArray();
		jadeBoxTemplate.gameObject.SetActive(value: false);
		for (int num = 0; num < 2; num++)
		{
			int index = num;
			StartSetupWidget startSetupWidget = characterSetupList[num];
			startSetupWidget.GetComponent<Button>().onClick.AddListener(() =>
			{
				SelectType(index);
			});
			startSetupWidget.DeckButton.onClick.AddListener(() =>
			{
				deckHolder.Clear();
				switch (index)
				{
				case 0:
				{
					foreach (string item2 in _player.Config.DeckA)
					{
						Card card2 = LBoL.Core.Library.CreateCard(item2);
						deckHolder.AddCardWidget(card2);
					}
					string t2 = _player.ShortName + "Game.Deck".Localize() + "A";
					deckHolder.SetTitle(t2, "Cards.Show".Localize());
					break;
				}
				case 1:
				{
					foreach (string item3 in _player.Config.DeckB)
					{
						Card card = LBoL.Core.Library.CreateCard(item3);
						deckHolder.AddCardWidget(card);
					}
					string t = _player.ShortName + "Game.Deck".Localize() + "B";
					deckHolder.SetTitle(t, "Cards.Show".Localize());
					break;
				}
				}
				CanvasGroup component = deckHolder.GetComponent<CanvasGroup>();
				component.DOKill();
				component.DOFade(1f, 0.4f).From(0f).SetUpdate(isIndependentUpdate: true);
				deckHolder.gameObject.SetActive(value: true);
				deckReturnButton.interactable = true;
			});
		}
		PlayerUnit[] players = _players;
		foreach (PlayerUnit player in players)
		{
			CharacterButtonWidget characterButtonWidget = UnityEngine.Object.Instantiate(characterSelectButtonTemplate, characterSelectPanel.transform);
			_playerButtons.Add(player.Config, characterButtonWidget);
			characterButtonWidget.GetComponent<Button>().onClick.AddListener(() =>
			{
				int num3 = _players.FindIndexOf((PlayerUnit p) => p.Id == player.Id);
				SelectPlayer(num3, instant: true);
				_currentPanelPhase = 2;
				characterSelectPanel.blocksRaycasts = false;
				backgroundManaGroup.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
				Sequence s = DOTween.Sequence();
				s.Append(characterSelectPanel.DOFade(0f, 0.2f).OnComplete(() =>
				{
					characterSelectPanel.gameObject.SetActive(value: false);
					characterSelectPanel.blocksRaycasts = true;
				})).Join(backgroundRotationRoot.DOLocalRotate(Vector3.zero, 0.4f).From(new Vector3(-66f, 0f, 0f))).Join(backgroundManaPanel.transform.DOScale(2.5f, 0.6f))
					.Join(backgroundRotationRoot.DOScale(Vector3.one, 0.6f));
				foreach (Transform value2 in backgroundManaList.Values)
				{
					value2.transform.localEulerAngles = Vector3.zero;
					Image component = value2.GetChild(0).GetComponent<Image>();
					s.Join(component.DOFade(0f, 0.6f).From(1f));
				}
				s.AppendCallback(() =>
				{
					characterPanelTopRoot.gameObject.SetActive(value: true);
				}).Append(characterPanelTopRoot.DOFade(1f, 0.2f).From(0f)).Join(characterPanelBottomRoot.DOFade(1f, 0.2f).From(0f))
					.Join(backgroundOuterRing.GetComponent<Image>().DOFade(0.2f, 0.2f).From(0f))
					.Join(backgroundRotationRoot.DOLocalRotate(new Vector3(0f, 0f, (num3 - 1) * 72), 0.2f))
					.SetUpdate(isIndependentUpdate: true);
				foreach (Transform value3 in backgroundManaList.Values)
				{
					s.Join(value3.DOLocalRotate(new Vector3(0f, 0f, (num3 - 1) * -72), 0.2f));
				}
			});
			characterButtonWidget.GetComponent<Image>().sprite = (headPicList.TryGetValue(player.Id, out var value) ? value : lockedHeadPic);
		}
		InitialForSeed();
		InitialForPuzzle();
		InitialForJadeBox();
		characterLeftButton.onClick.AddListener(() =>
		{
			SelectPlayer(_playerIndex - 1);
		});
		characterRightButton.onClick.AddListener(() =>
		{
			SelectPlayer(_playerIndex + 1);
		});
		difficultyLeftButton.onClick.AddListener(() =>
		{
			SelectDifficulty(_difficultyIndex - 1);
		});
		difficultyRightButton.onClick.AddListener(() =>
		{
			SelectDifficulty(_difficultyIndex + 1);
		});
		deckReturnButton.onClick.AddListener(() =>
		{
			deckReturnButton.interactable = false;
			CanvasGroup component = deckHolder.GetComponent<CanvasGroup>();
			component.DOKill();
			TweenerCore<float, float, FloatOptions> tweenerCore = component.DOFade(0f, 0.4f).SetUpdate(isIndependentUpdate: true).From(1f);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
			{
				deckHolder.gameObject.SetActive(value: false);
			}));
		});
		reviewCharacterButton.onClick.AddListener(() =>
		{
			_currentPanelPhase = 1;
			characterPanelTopRoot.blocksRaycasts = false;
			Sequence s = DOTween.Sequence();
			s.Append(characterPanelTopRoot.DOFade(0f, 0.2f).OnComplete(() =>
			{
				characterPanelTopRoot.gameObject.SetActive(value: false);
				characterPanelTopRoot.blocksRaycasts = true;
			})).Join(characterPanelBottomRoot.DOFade(0f, 0.2f).From(1f)).Join(backgroundRotationRoot.DOLocalRotate(new Vector3(-66f, 0f, 0f), 0.6f).From(Vector3.zero))
				.Join(backgroundOuterRing.GetComponent<Image>().DOFade(0f, 0.2f).From(0.2f))
				.Join(backgroundManaPanel.transform.DOScale(1f, 0.6f).From(2.5f))
				.Join(backgroundRotationRoot.DOScale(new Vector3(1.3f, 1.8f, 1f), 0.6f).From(Vector3.one))
				.Join(backgroundManaGroup.GetComponent<RectTransform>().DOAnchorPos(new Vector2(0f, 160f), 0.6f).From(Vector2.zero));
			foreach (Transform value4 in backgroundManaList.Values)
			{
				s.Join(value4.DOLocalRotate(new Vector3(66f, 0f, 0f), 0.6f).From(Vector3.zero));
				Image component = value4.GetChild(0).GetComponent<Image>();
				s.Join(component.DOFade(1f, 0.6f).From(0f));
			}
			s.AppendCallback(() =>
			{
				foreach (var (playerUnitConfig2, characterButtonWidget3) in _playerButtons)
				{
					characterButtonWidget3.gameObject.SetActive(value: true);
					characterButtonWidget3.gameObject.GetComponent<Image>().DOFade(1f, 0.2f).From(0f);
					List<ManaColor> list = new List<ManaColor>();
					foreach (ManaColor key in backgroundManaList.Keys)
					{
						if (playerUnitConfig2.InitialMana.HasColor(key))
						{
							list.Add(key);
						}
					}
					Vector3 normalized = (backgroundManaList[list[1]].position - backgroundManaList[list[0]].position).normalized;
					float num3 = Vector3.Distance(backgroundManaList[list[1]].position, backgroundManaList[list[0]].position);
					characterButtonWidget3.transform.position = normalized * (num3 * 0.5f) + backgroundManaList[list[0]].position;
				}
				characterSelectPanel.gameObject.SetActive(value: true);
			}).SetUpdate(isIndependentUpdate: true);
			s.Append(characterSelectPanel.DOFade(1f, 0.2f).From(0f));
		});
		characterConfirmButton.onClick.AddListener(() =>
		{
			SelectDifficulty(1, immediate: true);
			_currentPanelPhase = 3;
			characterPanelRoot.DOKill();
			difficultyPanelRoot.DOKill();
			difficultyPanelBg.DOKill();
			difficultyPanelRoot.gameObject.SetActive(value: true);
			Sequence sequence = DOTween.Sequence();
			sequence.Join(characterPanelRoot.DOFade(0f, 0.2f).From(1f));
			sequence.Join(difficultyPanelRoot.DOFade(1f, 0.2f).From(0f));
			sequence.Join(difficultyPanelBg.DOScaleY(1f, 0.4f).From(0f));
			sequence.OnComplete(() =>
			{
				characterPanelRoot.gameObject.SetActive(value: false);
			}).SetUpdate(isIndependentUpdate: true).SetTarget(characterPanelRoot);
		});
		returnButton.onClick.AddListener(() =>
		{
			switch (_currentPanelPhase)
			{
			case 1:
				Hide();
				break;
			case 2:
				Hide();
				break;
			case 3:
			{
				characterPanelRoot.DOKill();
				difficultyPanelRoot.DOKill();
				characterPanelRoot.gameObject.SetActive(value: true);
				Sequence sequence = DOTween.Sequence();
				sequence.Join(characterPanelRoot.DOFade(1f, 0.2f).From(0f));
				sequence.Join(difficultyPanelRoot.DOFade(0f, 0.2f).From(1f));
				sequence.OnComplete(() =>
				{
					difficultyPanelRoot.gameObject.SetActive(value: false);
				}).SetUpdate(isIndependentUpdate: true).SetTarget(characterPanelRoot);
				_currentPanelPhase = 2;
				break;
			}
			}
		});
		difficultyConfirmButton.onClick.AddListener(() =>
		{
			List<PuzzleFlag> list = new List<PuzzleFlag>();
			foreach (var (item, puzzleToggleWidget2) in _puzzleToggles)
			{
				if (puzzleToggleWidget2.Toggle.isOn)
				{
					list.Add(item);
				}
			}
			PuzzleFlag puzzles = PuzzleFlags.FromComponents(list);
			PlayerUnit playerUnit = LBoL.Core.Library.CreatePlayerUnit(_player.GetType());
			playerUnit.SetUs(_typeCandidate.Us);
			PlayerType playerType = _selectedType switch
			{
				0 => PlayerType.TypeA, 
				1 => PlayerType.TypeB, 
				_ => throw new ArgumentOutOfRangeException(), 
			};
			IEnumerable<JadeBox> jadeBoxes = from pair in _jadeBoxToggles
				where pair.Value.IsOn
				select pair.Key;
			ulong result;
			if (_seedString == null)
			{
				GameMaster.StartGame(_selectedDifficulty, puzzles, playerUnit, playerType, _typeCandidate.Exhibit, null, _typeCandidate.Deck, _stages, _debutAdventure, jadeBoxes, (!gameModeSwitch.IsOn) ? GameMode.FreeMode : GameMode.StoryMode, randomResultSwitch.IsOn);
			}
			else if (RandomGen.TryParseSeed(_seedString, out result))
			{
				GameMaster.StartGame(result, _selectedDifficulty, puzzles, playerUnit, playerType, _typeCandidate.Exhibit, null, _typeCandidate.Deck, _stages, _debutAdventure, jadeBoxes, (!gameModeSwitch.IsOn) ? GameMode.FreeMode : GameMode.StoryMode, randomResultSwitch.IsOn);
			}
		});
		gameModeSwitch.AddListener((bool flag) =>
		{
			if (flag)
			{
				_modeTooltip.SetWithGeneralKey("StartGame.StoryMode", "StartGame.StoryDescription");
			}
			else
			{
				_modeTooltip.SetWithGeneralKey("StartGame.FreeMode", "StartGame.FreeDescription");
			}
			RefreshDifficultyConfirm();
		});
		randomResultSwitch.AddListener((bool flag) =>
		{
			GameMaster.DefaultShowRandomResult = flag;
			if (flag)
			{
				_randomTooltip.SetWithGeneralKey("StartGame.ShowRandomResultTitle", "StartGame.ShowRandomResultDescription");
			}
			else
			{
				_randomTooltip.SetWithGeneralKey("StartGame.NotShowRandomResultTitle", "StartGame.NotShowRandomResultDescription");
			}
		});
		seedButton.onClick.AddListener(OnSeedButtonClicked);
		seedConfirmButton.onClick.AddListener(OnSeedConfirmButtonClicked);
		seedCancelButton.onClick.AddListener(OnSeedCancelButtonClicked);
		seedSetImage.fillAmount = 0f;
		jadeBoxButton.onClick.AddListener(OnJadeBoxButtonClicked);
		jadeBoxReturnButton.onClick.AddListener(OnJadeBoxReTurnButtonClicked);
		jadeBoxSetImage.fillAmount = 0f;
		SelectPlayer(-2);
		SelectDifficulty(1, immediate: true);
	}

	protected override void OnShowing(StartGameData data)
	{
		_stages = data.StagesCreateFunc();
		_seedString = null;
		_debutAdventure = data.DebutAdventure;
		_currentPanelPhase = 2;
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.StartGame);
		replayOpeningButton.gameObject.SetActive(Singleton<GameMaster>.Instance.CurrentProfile?.OpeningPlayed ?? false);
		UiManager.PushActionHandler(this);
		foreach (var (playerUnitConfig2, characterButtonWidget2) in _playerButtons)
		{
			characterButtonWidget2.Interactable = playerUnitConfig2.UnlockLevel.HasValue;
		}
		SetPuzzleStatus();
		SetJadeBoxStatus();
		backgroundOuterRing.DOLocalRotate(new Vector3(0f, 0f, -360f), 20f, RotateMode.FastBeyond360).SetUpdate(isIndependentUpdate: true).SetLoops(-1, LoopType.Incremental)
			.SetEase(Ease.Linear)
			.SetLink(gameObject);
		difficultyPanelRotationBg.DOLocalRotate(new Vector3(0f, 0f, 360f), 200f, RotateMode.FastBeyond360).SetUpdate(isIndependentUpdate: true).SetLoops(-1, LoopType.Incremental)
			.SetEase(Ease.Linear)
			.SetLink(gameObject);
		difficultyPanelRoot.gameObject.SetActive(value: false);
		characterPanelRoot.gameObject.SetActive(value: true);
		characterPanelTopRoot.gameObject.SetActive(value: true);
		characterPanelBottomRoot.gameObject.SetActive(value: true);
		characterPanelRoot.alpha = 1f;
		characterPanelTopRoot.alpha = 1f;
		characterPanelBottomRoot.alpha = 1f;
		characterSelectPanel.gameObject.SetActive(value: false);
		backgroundManaPanel.gameObject.SetActive(value: true);
		backgroundOuterRing.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.2f);
		backgroundManaPanel.alpha = 1f;
		backgroundManaGroup.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		backgroundRotationRoot.localEulerAngles = Vector3.zero;
		backgroundManaPanel.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
		foreach (Transform value in backgroundManaList.Values)
		{
			value.localEulerAngles = Vector3.zero;
			value.GetChild(0).GetComponent<Image>().DOFade(0f, 0f);
		}
		SelectPlayer(0, instant: true);
		randomResultSwitch.IsOn = GameMaster.DefaultShowRandomResult;
		GameDifficulty? gameDifficulty = null;
		if (Singleton<GameMaster>.Instance.CurrentProfile != null)
		{
			gameDifficulty = Singleton<GameMaster>.Instance.CurrentProfile.HighestSuccessDifficulty;
		}
		difficultyHint.SetActive(!gameDifficulty.HasValue);
	}

	protected override void OnHiding()
	{
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Idle);
		UiManager.PopActionHandler(this);
	}

	public override void OnLocaleChanged()
	{
		base.OnLocaleChanged();
		for (int i = 0; i < 4; i++)
		{
			difficultyText[i].text = ("Tooltip.Difficulty" + Difficulties[i].ToString() + ".Description").Localize();
		}
		JadeBoxLocalize();
	}

	void IInputActionHandler.OnConfirm()
	{
		if (seedPanelRoot.gameObject.activeSelf)
		{
			seedConfirmButton.onClick.Invoke();
		}
		else if (_currentPanelPhase == 2 && characterConfirmButton.interactable)
		{
			characterConfirmButton.onClick.Invoke();
		}
		else if (_currentPanelPhase == 3 && difficultyConfirmButton.interactable)
		{
			difficultyConfirmButton.onClick.Invoke();
		}
	}

	void IInputActionHandler.OnCancel()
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
		else if (seedPanelRoot.gameObject.activeSelf)
		{
			seedCancelButton.onClick.Invoke();
		}
		else if (deckHolder.gameObject.activeSelf)
		{
			deckReturnButton.onClick.Invoke();
		}
		else if (returnButton.gameObject.activeSelf)
		{
			returnButton.onClick.Invoke();
		}
	}

	void IInputActionHandler.OnNavigate(NavigateDirection dir)
	{
		if (_currentPanelPhase == 2)
		{
			if (dir == NavigateDirection.Left && characterLeftButton.interactable)
			{
				characterLeftButton.onClick.Invoke();
			}
			if (dir == NavigateDirection.Right && characterRightButton.interactable)
			{
				characterRightButton.onClick.Invoke();
			}
		}
		else if (_currentPanelPhase == 3)
		{
			if (dir == NavigateDirection.Left && difficultyLeftButton.interactable)
			{
				difficultyLeftButton.onClick.Invoke();
			}
			if (dir == NavigateDirection.Right && difficultyRightButton.interactable)
			{
				difficultyRightButton.onClick.Invoke();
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

	private void SelectPlayer(int index, bool instant = false)
	{
		if (gameModeSwitch.IsOn)
		{
			gameModeSwitch.IsOn = false;
		}
		int num = ((index > _playerIndex) ? 1 : (-1));
		if (index == -1)
		{
			index = _players.Count() - 1;
			num = -1;
		}
		if (index == _players.Count())
		{
			index = 0;
			num = 1;
		}
		if (index == -2)
		{
			_playerIndex = index;
			_player = null;
			_typeCandidate = null;
			_typeCandidates = null;
			SelectType(-1);
		}
		else
		{
			int num2 = 2;
			for (int i = 0; i < 5; i++)
			{
				int num3 = i - num2 + index;
				if (num3 < 0)
				{
					num3 += _players.Count();
				}
				if (num3 >= _players.Count())
				{
					num3 -= _players.Count();
				}
				characterStandPicList[i].GetComponentInChildren<Image>().sprite = standPicList[_players[num3].Id];
				if (!instant)
				{
					if ((i == 0 && num == -1) || (i == 4 && num == 1))
					{
						characterStandPicList[i].DOFade(_standPicAlpha[i], 0.2f).From(0f).SetUpdate(isIndependentUpdate: true);
						continue;
					}
					characterStandPicList[i].transform.DOScale(_standPicScale[i], 0.2f).From(_standPicScale[i + num]).SetUpdate(isIndependentUpdate: true);
					characterStandPicList[i].GetComponent<RectTransform>().DOLocalMoveX(_standPicX[i], 0.2f).From(_standPicX[i + num])
						.SetUpdate(isIndependentUpdate: true);
					characterStandPicList[i].GetComponent<RectTransform>().DOLocalMoveY(_standPicY[i], 0.2f).From(_standPicY[i + num])
						.SetUpdate(isIndependentUpdate: true);
					characterStandPicList[i].DOFade(_standPicAlpha[i], 0.2f).From(_standPicAlpha[i + num]).SetUpdate(isIndependentUpdate: true);
				}
			}
			if (instant)
			{
				foreach (Transform value in backgroundManaList.Values)
				{
					value.transform.localEulerAngles = new Vector3(0f, 0f, (index - 1) * -72);
				}
				backgroundRotationRoot.localEulerAngles = new Vector3(0f, 0f, (index - 1) * 72);
			}
			else
			{
				characterSetupRoot.alpha = 0f;
				characterSetupRoot.DOKill();
				characterSetupRoot.DOFade(1f, 0.2f).SetDelay(0.4f).SetUpdate(isIndependentUpdate: true);
				foreach (Transform value2 in backgroundManaList.Values)
				{
					value2.transform.DOComplete();
					value2.transform.DOLocalRotate(new Vector3(0f, 0f, num * -72), 0.2f).SetRelative().SetUpdate(isIndependentUpdate: true);
				}
				backgroundRotationRoot.DOComplete();
				backgroundRotationRoot.DOLocalRotate(new Vector3(0f, 0f, num * 72), 0.2f).SetRelative().SetUpdate(isIndependentUpdate: true);
			}
			_playerIndex = index;
			_player = _players[index];
			mainStandPic.sprite = standPicList[_player.Id];
			mainStandPicShadow.sprite = standPicList[_player.Id];
			_typeCandidate = null;
			PlayerUnitConfig config = _player.Config;
			_typeCandidates = new TypeCandidate[2]
			{
				new TypeCandidate
				{
					Name = "TypeA",
					Us = LBoL.Core.Library.CreateUs(config.UltimateSkillA),
					Exhibit = LBoL.Core.Library.CreateExhibit(config.ExhibitA),
					Deck = config.DeckA.Select(LBoL.Core.Library.CreateCard).ToArray()
				},
				new TypeCandidate
				{
					Name = "TypeB",
					Us = LBoL.Core.Library.CreateUs(config.UltimateSkillB),
					Exhibit = LBoL.Core.Library.CreateExhibit(config.ExhibitB),
					Deck = config.DeckB.Select(LBoL.Core.Library.CreateCard).ToArray()
				}
			};
			foreach (var (index2, typeCandidate) in _typeCandidates.WithIndices())
			{
				characterSetupList[index2].Set(typeCandidate.Us, typeCandidate.Exhibit);
			}
			characterStatusWidget.SetCharacter(_player);
			SelectType(0);
		}
		RefreshConfirm();
	}

	private void SelectType(int index)
	{
		_selectedType = index;
		foreach (StartSetupWidget characterSetup in characterSetupList)
		{
			characterSetup.SelectThisSkill(active: false);
		}
		if (index == -1)
		{
			_typeCandidate = null;
			return;
		}
		_typeCandidate = _typeCandidates[index];
		characterSetupList[index].SelectThisSkill(active: true);
		ManaGroup initialMana = _player.Config.InitialMana;
		ManaColor? baseManaColor = characterSetupList[index].Exhibit.Config.BaseManaColor;
		ManaGroup manaGroup;
		if (baseManaColor.HasValue)
		{
			ManaColor valueOrDefault = baseManaColor.GetValueOrDefault();
			manaGroup = ManaGroup.Single(valueOrDefault);
		}
		else
		{
			manaGroup = ManaGroup.Empty;
		}
		ManaGroup manaGroup2 = manaGroup;
		characterStatusWidget.SetSetup(initialMana + manaGroup2, (index == 0) ? _player.Config.DifficultyA : _player.Config.DifficultyB);
	}

	private void SelectDifficulty(int index, bool immediate = false)
	{
		if (_player != null)
		{
			ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
			GameDifficulty? highestDifficulty = currentProfile.GetHighestDifficulty(_player.Id);
			GameDifficulty? highestPerfectDifficulty = currentProfile.GetHighestPerfectDifficulty(_player.Id);
			int num = 2;
			if (currentProfile.HighestSuccessDifficulty == GameDifficulty.Lunatic)
			{
				num = 3;
			}
			DifficultyGroup difficultyGroup = difficultyGroups[index];
			if (index >= num)
			{
				bool flag = false;
				if (highestPerfectDifficulty.HasValue && highestPerfectDifficulty >= Difficulties[index - 1])
				{
					flag = true;
				}
				else if (highestDifficulty.HasValue && highestDifficulty >= Difficulties[index - 1])
				{
					flag = true;
				}
				if (!flag)
				{
					difficultyGroup.SetLocked(locked: true);
					_isDifficultyLock = true;
				}
				else
				{
					_isDifficultyLock = false;
					difficultyGroup.SetLocked(locked: false);
				}
			}
			else
			{
				_isDifficultyLock = false;
				difficultyGroup.SetLocked(locked: false);
			}
			if (highestPerfectDifficulty.HasValue && highestPerfectDifficulty >= Difficulties[index])
			{
				difficultyGroup.SetClearState(ClearState.PerfectCleared);
			}
			else if (highestDifficulty.HasValue && highestDifficulty >= Difficulties[index])
			{
				difficultyGroup.SetClearState(ClearState.Cleared);
			}
			else
			{
				difficultyGroup.SetClearState(ClearState.NotCleared);
			}
		}
		difficultyLeftButton.interactable = index > 0;
		difficultyRightButton.interactable = index < Difficulties.Length - 1;
		if (immediate)
		{
			foreach (var item in difficultyGroups.WithIndices())
			{
				var (num2, _) = item;
				item.elem.SetDifficultyActive(num2 == index);
			}
		}
		else
		{
			AudioManager.PlayUi("Slide");
			foreach (var item2 in difficultyGroups.WithIndices())
			{
				var (num3, _) = item2;
				item2.elem.SetDifficultyActive(num3 == index || num3 == _difficultyIndex);
			}
			if (index > _difficultyIndex)
			{
				difficultyGroups[index].FadeIn(tweenMoveX, tweenTime);
				difficultyGroups[_difficultyIndex].FadeOut(0f - tweenMoveX, tweenTime);
			}
			else
			{
				difficultyGroups[index].FadeIn(0f - tweenMoveX, tweenTime);
				difficultyGroups[_difficultyIndex].FadeOut(tweenMoveX, tweenTime);
			}
		}
		_difficultyIndex = index;
		_selectedDifficulty = Difficulties[index];
		RefreshDifficultyConfirm();
	}

	private void RefreshConfirm()
	{
		if (_playerIndex >= 0)
		{
			int? unlockLevel = _players[_playerIndex].Config.UnlockLevel;
			bool interactable = true;
			if (!unlockLevel.HasValue)
			{
				characterHintRoot.gameObject.SetActive(value: true);
				characterHint.text = "StartGame.NotReadyHint".Localize();
				interactable = false;
			}
			else if (unlockLevel > Singleton<GameMaster>.Instance.CurrentProfileLevel)
			{
				characterHintRoot.gameObject.SetActive(value: true);
				characterHint.text = string.Format("StartGame.IsLockHint".Localize(), unlockLevel);
				interactable = false;
			}
			else
			{
				characterHintRoot.gameObject.SetActive(value: false);
			}
			characterConfirmButton.interactable = interactable;
		}
	}

	private void RefreshDifficultyConfirm()
	{
		bool flag = !gameModeSwitch.IsOn && !_isDifficultyLock;
		_confirmTooltip.enabled = !flag;
		difficultyConfirmButton.interactable = flag;
		if (gameModeSwitch.IsOn)
		{
			_confirmTooltip.SetWithGeneralKey("Explain.Title", "StartGame.NoStoryMode");
		}
		if (_isDifficultyLock)
		{
			_confirmTooltip.SetWithGeneralKey("StartGame.NeedClear");
		}
	}

	public void UI_ReplayOpening()
	{
		VnPanel panel = UiManager.GetPanel<VnPanel>();
		panel.ResetComic();
		panel.RunDialog("Opening", new DialogStorage(), new Yarn.Library());
	}

	private void InitialForPuzzle()
	{
		ToggleStatus = PuzzleToggleState.None;
		puzzleContent.DestroyChildren();
		for (int i = 0; i < PuzzleFlags.AllPuzzleFlags.Count; i++)
		{
			PuzzleToggleWidget puzzleToggleWidget = UnityEngine.Object.Instantiate(puzzleToggleTemplate, puzzleContent);
			_puzzleToggles.Add(PuzzleFlags.AllPuzzleFlags[i], puzzleToggleWidget);
			if (i == PuzzleFlags.AllPuzzleFlags.Count - 1)
			{
				puzzleToggleWidget.SetEnd();
			}
			puzzleToggleWidget.SetPuzzle(PuzzleFlags.AllPuzzleFlags[i]);
			puzzleToggleWidget.Toggle.isOn = false;
			puzzleToggleWidget.Toggle.onValueChanged.AddListener((bool on) =>
			{
				ToggleStatus = PuzzleToggleState.Part;
				if (on)
				{
					if (_puzzleToggles.Values.All((PuzzleToggleWidget w) => w.IsLock || w.Toggle.isOn))
					{
						ToggleStatus = PuzzleToggleState.All;
						puzzleSelectAllToggle.toggle.isOn = true;
					}
				}
				else
				{
					puzzleSelectAllToggle.toggle.isOn = false;
					if (_puzzleToggles.Values.All((PuzzleToggleWidget w) => w.IsLock || !w.Toggle.isOn))
					{
						ToggleStatus = PuzzleToggleState.None;
					}
				}
			});
		}
		puzzleSelectAllToggle.toggle.isOn = false;
		puzzleSelectAllToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			if (on)
			{
				ToggleStatus = PuzzleToggleState.All;
				{
					foreach (PuzzleToggleWidget value in _puzzleToggles.Values)
					{
						if (!value.IsLock)
						{
							value.Toggle.isOn = true;
						}
					}
					return;
				}
			}
			if (ToggleStatus == PuzzleToggleState.All)
			{
				ToggleStatus = PuzzleToggleState.None;
				foreach (PuzzleToggleWidget value2 in _puzzleToggles.Values)
				{
					if (!value2.IsLock)
					{
						value2.Toggle.isOn = false;
					}
				}
			}
		});
	}

	private void SetPuzzleStatus()
	{
		int num = 0;
		for (int i = 0; i < PuzzleFlags.AllPuzzleFlags.Count; i++)
		{
			bool flag = Singleton<GameMaster>.Instance.CurrentProfileLevel >= PuzzleConfig.AllConfig()[i].UnlockLevel;
			_puzzleToggles.Values.ToList()[i].IsLock = !flag;
			if (flag)
			{
				num++;
			}
		}
		puzzleSelectAllGroup.SetActive(num > 1);
		foreach (PuzzleToggleWidget value in _puzzleToggles.Values)
		{
			value.Toggle.isOn = false;
		}
	}

	private void InitialForSeed()
	{
		_setSeed = false;
	}

	private void OnSeedButtonClicked()
	{
		seedPanelRoot.SetActive(value: true);
		seedCanvasGroup.DOFade(1f, 0.2f).From(0f).OnComplete(() =>
		{
			seedCanvasGroup.interactable = true;
		})
			.SetUpdate(isIndependentUpdate: true);
		seedInputText.text = _seedString ?? "";
	}

	private void OnSeedConfirmButtonClicked()
	{
		ulong result;
		if (seedInputText.text == "")
		{
			_seedString = null;
			CloseSeedPanel(false);
		}
		else if (!RandomGen.TryParseSeed(seedInputText.text, out result))
		{
			seedTipText.DOKill();
			DOTween.Sequence().Append(seedTipText.DOFade(1f, 0.2f).From(0f)).AppendInterval(1f)
				.Append(seedTipText.DOFade(0f, 0.2f).From(1f))
				.SetTarget(seedTipText)
				.SetUpdate(isIndependentUpdate: true);
		}
		else
		{
			_seedString = seedInputText.text;
			CloseSeedPanel(true);
		}
	}

	private void OnSeedCancelButtonClicked()
	{
		CloseSeedPanel(null);
	}

	private void CloseSeedPanel(bool? setSeed)
	{
		seedCanvasGroup.interactable = false;
		seedCanvasGroup.DOFade(0f, 0.2f).From(1f).OnComplete(() =>
		{
			seedPanelRoot.SetActive(value: false);
			if (setSeed.HasValue)
			{
				_setSeed = setSeed.Value;
				SetNoClearHint();
				if (_setSeed)
				{
					if (seedSetImage.fillAmount < 1f)
					{
						seedSetImage.DOFillAmount(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
					}
				}
				else if (seedSetImage.fillAmount > 0f)
				{
					seedSetImage.DOFillAmount(0f, 0.3f).SetUpdate(isIndependentUpdate: true);
				}
			}
		})
			.SetUpdate(isIndependentUpdate: true);
	}

	private void InitialForJadeBox()
	{
		jadeBoxContent.DestroyChildren();
		foreach (JadeBoxConfig item in from pair in LBoL.Core.Library.EnumerateJadeBoxTypes()
			select pair.Item2 into config
			orderby config.Index
			select config)
		{
			JadeBoxToggle toggle = UnityEngine.Object.Instantiate(jadeBoxTemplate, jadeBoxContent);
			JadeBox jadeBox = LBoL.Core.Library.CreateJadeBox(item.Id);
			toggle.JadeBox = jadeBox;
			toggle.gameObject.SetActive(value: true);
			_jadeBoxToggles.Add(jadeBox, toggle);
			List<string> labels = item.Group.ToList();
			toggle.Toggle.onValueChanged.AddListener((bool isOn) =>
			{
				AudioManager.Button((!isOn) ? 1 : 0);
				if (isOn)
				{
					foreach (string group in labels)
					{
						foreach (JadeBoxToggle item2 in from pair in _jadeBoxToggles
							where pair.Key.Config.Group.Contains(@group)
							select pair.Value)
						{
							item2.Toggle.SetIsOnWithoutNotify(value: false);
						}
					}
					toggle.Toggle.SetIsOnWithoutNotify(value: true);
				}
				RefreshJadeBoxIcon();
			});
		}
		SetNoClearHint();
	}

	private void JadeBoxLocalize()
	{
		foreach (JadeBoxToggle value in _jadeBoxToggles.Values)
		{
			value.Refresh();
		}
	}

	private void SetJadeBoxStatus()
	{
		bool flag = Singleton<GameMaster>.Instance.CurrentProfileLevel >= 10;
		jadeBoxButton.interactable = flag;
		_jadeBoxTooltip.enabled = !flag;
		jadeBoxLockImage.gameObject.SetActive(!flag);
		jadeBoxText.color = (flag ? Color.white : new Color(1f, 1f, 1f, 0.2f));
	}

	private void OnJadeBoxButtonClicked()
	{
		jadeBoxPanelRoot.SetActive(value: true);
		jadeBoxCanvasGroup.DOFade(1f, 0.2f).From(0f).OnComplete(() =>
		{
			jadeBoxCanvasGroup.interactable = true;
		})
			.SetUpdate(isIndependentUpdate: true);
		RefreshJadeBoxIcon();
	}

	private void RefreshJadeBoxIcon()
	{
		jadeBoxCount.text = "StartGame.JadeBoxSelectedCount".LocalizeFormat(ActiveJadeBoxCount, 3);
		jadeBoxCount.color = ((ActiveJadeBoxCount < 3) ? Color.white : Color.yellow);
		foreach (KeyValuePair<JadeBox, JadeBoxToggle> jadeBoxToggle in _jadeBoxToggles)
		{
			jadeBoxToggle.Value.bg.color = (jadeBoxToggle.Value.IsOn ? Color.white : new Color(1f, 1f, 1f, 0.2f));
		}
		if (ActiveJadeBoxCount >= 3)
		{
			foreach (KeyValuePair<JadeBox, JadeBoxToggle> jadeBoxToggle2 in _jadeBoxToggles)
			{
				if (!jadeBoxToggle2.Value.IsOn)
				{
					jadeBoxToggle2.Value.icon.color = new Color(0.5f, 0.5f, 0.5f, 0.5f);
					jadeBoxToggle2.Value.Toggle.enabled = false;
				}
			}
			return;
		}
		foreach (KeyValuePair<JadeBox, JadeBoxToggle> jadeBoxToggle3 in _jadeBoxToggles)
		{
			jadeBoxToggle3.Value.icon.color = Color.white;
			jadeBoxToggle3.Value.Toggle.enabled = true;
		}
	}

	private void OnJadeBoxReTurnButtonClicked()
	{
		jadeBoxCanvasGroup.interactable = false;
		jadeBoxCanvasGroup.DOFade(0f, 0.2f).From(1f).OnComplete(() =>
		{
			jadeBoxPanelRoot.SetActive(value: false);
			SetNoClearHint();
			if (ActiveJadeBoxCount > 0)
			{
				if (jadeBoxSetImage.fillAmount < 1f)
				{
					jadeBoxSetImage.DOFillAmount(1f, 0.3f).SetUpdate(isIndependentUpdate: true);
				}
			}
			else if (jadeBoxSetImage.fillAmount > 0f)
			{
				jadeBoxSetImage.DOFillAmount(0f, 0.3f).SetUpdate(isIndependentUpdate: true);
			}
		})
			.SetUpdate(isIndependentUpdate: true);
	}

	private void SetNoClearHint()
	{
		noClearHint.gameObject.SetActive(_setSeed || ActiveJadeBoxCount > 0);
	}
}
