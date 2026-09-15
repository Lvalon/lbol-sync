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
using LBoL.EntityLib.PlayerUnits;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Dialogs;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Yarn;

namespace LBoL.Presentation.UI.Panels;

public class StartGamePanel : UiPanel<StartGameData>, IInputActionHandler
{
	public enum PuzzleToggleState
	{
		All,
		Part,
		None
	}

	private class TypeCandidate
	{
		public string Name { get; set; }

		public UltimateSkill Us { get; set; }

		public Exhibit Exhibit { get; set; }

		public Card[] Deck { get; set; }
	}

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

	[Header("全局")]
	[SerializeField]
	private CanvasGroup backgroundManaPanel;

	[SerializeField]
	private Transform backgroundRotationRoot;

	[SerializeField]
	private CanvasGroup basicGroup;

	[SerializeField]
	private Transform backgroundOuterRing;

	[SerializeField]
	private Transform backgroundInnerRing;

	[SerializeField]
	private Transform backgroundManaGroup;

	[SerializeField]
	private AssociationList<ManaColor, Transform> backgroundManaList;

	[SerializeField]
	private CanvasGroup nonBasicGroup;

	[SerializeField]
	private AssociationList<ManaColor, Sprite> nonBasicManaSprites;

	[SerializeField]
	private Image nonBasicLeftColor;

	[SerializeField]
	private Image nonBasicRightColor;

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
	private Transform characterHintIcon;

	[SerializeField]
	private TextMeshProUGUI characterHint;

	[SerializeField]
	private GameObject characterHintRoot;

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
	private CommonButtonWidget replayOpeningButton;

	[Header("难度")]
	[SerializeField]
	private CanvasGroup difficultyPanelRoot;

	[SerializeField]
	private CanvasGroup difficultyMainPanelRoot;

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

	private List<PlayerUnit> _players;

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

	private Sequence _hintIconSeq;

	private Vector3 _hintIconDefaultScale;

	private float _hintIconDefaultY;

	private bool _hintIconDefaultsCached;

	private int _currentPanelPhase = 1;

	private bool _showingBasicRing = true;

	private Sequence _nonBasicTween;

	private const float TweenTime = 0.3f;

	private const float TweenMoveX = 1000f;

	private const bool CanEnterStoryMode = false;

	private PuzzleToggleState ToggleStatus { get; set; }

	private int ActiveJadeBoxCount => _jadeBoxToggles.Values.Count((JadeBoxToggle toggle) => toggle.IsOn);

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
		SteamDeckKeyboardHandler.Attach(seedInputText, seedConfirmButton.gameObject);
	}

	private void OnSeedButtonClicked()
	{
		seedPanelRoot.SetActive(value: true);
		seedCanvasGroup.DOFade(1f, 0.2f).From(0f).OnComplete(() =>
		{
			seedCanvasGroup.interactable = true;
			difficultyMainPanelRoot.interactable = false;
			GamepadNavigationManager.RefreshSelection();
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
			difficultyMainPanelRoot.interactable = true;
			GamepadNavigationManager.RefreshSelection();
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
			if (_jadeBoxToggles.Count == 0)
			{
				toggle.GetComponentInChildren<GamepadButtonCursor>().gameObject.AddComponent<GamepadNavigationOrigin>();
			}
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
		difficultyMainPanelRoot.interactable = false;
		jadeBoxPanelRoot.SetActive(value: true);
		jadeBoxCanvasGroup.DOFade(1f, 0.2f).From(0f).OnComplete(() =>
		{
			jadeBoxCanvasGroup.interactable = true;
			GamepadNavigationManager.RefreshSelection();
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
			difficultyMainPanelRoot.interactable = true;
			GamepadNavigationManager.RefreshSelection();
		})
			.SetUpdate(isIndependentUpdate: true);
	}

	private void SetNoClearHint()
	{
		noClearHint.gameObject.SetActive(_setSeed || ActiveJadeBoxCount > 0);
	}

	private static IEnumerable<PlayerUnit> GetSelectablePlayersForCurrentPlatform()
	{
		IEnumerable<PlayerUnit> selectablePlayers = LBoL.Core.Library.GetSelectablePlayers();
		if (!PlatformPresentationSettings.isSwitchLayout)
		{
			return selectablePlayers;
		}
		return selectablePlayers.Where((PlayerUnit p) => !(p is Alice));
	}

	private void Awake()
	{
		_modeTooltip = SimpleTooltipSource.CreateWithGeneralKey(gameModeSwitch.gameObject, "StartGame.FreeMode", "StartGame.FreeDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		_randomTooltip = SimpleTooltipSource.CreateWithGeneralKey(randomResultSwitch.gameObject, "StartGame.NotShowRandomResultTitle", "StartGame.NotShowRandomResultDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		_confirmTooltip = SimpleTooltipSource.CreateWithGeneralKey(difficultyConfirmButton.gameObject, "Explain.Title", "StartGame.NoStoryMode").WithPosition(TooltipDirection.Top, TooltipAlignment.Center);
		_puzzleTooltip = SimpleTooltipSource.CreateWithGeneralKey(puzzleHint, "StartGame.Puzzle", "StartGame.PuzzleHint").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		_jadeBoxTooltip = SimpleTooltipSource.CreateWithGeneralKey(jadeBoxButton.gameObject, "Explain.Title", "StartGame.JadeBoxLock").WithPosition(TooltipDirection.Top, TooltipAlignment.Center);
		_players = (from player in GetSelectablePlayersForCurrentPlatform()
			orderby player.Config.ShowOrder
			select player).ToList();
		jadeBoxTemplate.gameObject.SetActive(value: false);
		for (int num = 0; num < 2; num++)
		{
			int index = num;
			StartSetupWidget widget = characterSetupList[num];
			widget.GetComponent<Button>().onClick.AddListener(() =>
			{
				SelectType(index);
			});
			widget.DeckButton.onClick.AddListener(() =>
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
					string t2 = _player.ShortName + "Game.Deck".LocalizeFormat() + "A";
					deckHolder.SetTitle(t2, "Cards.Show".LocalizeFormat());
					break;
				}
				case 1:
				{
					foreach (string item3 in _player.Config.DeckB)
					{
						Card card = LBoL.Core.Library.CreateCard(item3);
						deckHolder.AddCardWidget(card);
					}
					string t = _player.ShortName + "Game.Deck".LocalizeFormat() + "B";
					deckHolder.SetTitle(t, "Cards.Show".LocalizeFormat());
					break;
				}
				}
				CanvasGroup component = deckHolder.GetComponent<CanvasGroup>();
				component.DOKill();
				component.DOFade(1f, 0.4f).From(0f).SetUpdate(isIndependentUpdate: true);
				deckHolder.gameObject.SetActive(value: true);
				deckReturnButton.interactable = true;
				characterPanelRoot.interactable = false;
				GamepadNavigationManager.RefreshSelection();
				GamepadNavigationManager.SetOverrideOrigin(widget.DeckButton.gameObject, "StartGamePanel");
			});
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
				GamepadNavigationManager.RefreshSelection();
			}));
			characterPanelRoot.interactable = true;
		});
		characterConfirmButton.onClick.AddListener(ConfirmSelectCharacter);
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
					GamepadNavigationManager.RefreshSelection();
				}).SetUpdate(isIndependentUpdate: true).SetTarget(characterPanelRoot);
				_currentPanelPhase = 2;
				break;
			}
			}
		});
		difficultyConfirmButton.onClick.AddListener(() =>
		{
			difficultyConfirmButton.interactable = false;
			difficultyLeftButton.interactable = false;
			difficultyRightButton.interactable = false;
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
		backgroundManaPanel.gameObject.SetActive(value: true);
		backgroundOuterRing.GetComponent<Image>().color = new Color(1f, 1f, 1f, 0.2f);
		backgroundManaPanel.alpha = 1f;
		backgroundManaGroup.GetComponent<RectTransform>().anchoredPosition = Vector2.zero;
		backgroundRotationRoot.localEulerAngles = Vector3.zero;
		backgroundManaPanel.transform.localScale = new Vector3(2.5f, 2.5f, 2.5f);
		SelectPlayer(0, instant: true);
		randomResultSwitch.IsOn = GameMaster.DefaultShowRandomResult;
		gameModeSwitch.IsOn = false;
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
		else if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			if (_currentPanelPhase == 2 && characterConfirmButton.interactable)
			{
				characterConfirmButton.onClick.Invoke();
			}
			else if (_currentPanelPhase == 3 && difficultyConfirmButton.interactable)
			{
				difficultyConfirmButton.onClick.Invoke();
			}
		}
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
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
		else if (jadeBoxPanelRoot.gameObject.activeSelf)
		{
			jadeBoxReturnButton.onClick.Invoke();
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
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice != InputDeviceType.MouseAndKeyboard)
		{
			return;
		}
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
		int num = ((index > _playerIndex) ? 1 : (-1));
		if (index == -1)
		{
			index = _players.Count - 1;
			num = -1;
		}
		if (index == _players.Count)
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
			for (int i = 0; i < 5; i++)
			{
				int num2 = i - 2 + index;
				if (num2 < 0)
				{
					num2 += _players.Count;
				}
				if (num2 >= _players.Count)
				{
					num2 -= _players.Count;
				}
				characterStandPicList[i].GetComponentInChildren<Image>().sprite = standPicList[_players[num2].Id];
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
			_playerIndex = index;
			_player = _players[index];
			PlayerUnitConfig config = _player.Config;
			if (gameModeSwitch.IsOn)
			{
				_ = _player is Reimu;
				gameModeSwitch.IsOn = false;
			}
			if (instant)
			{
				if (config.BasicRingOrder.HasValue)
				{
					int value = config.BasicRingOrder.Value;
					foreach (Transform value6 in backgroundManaList.Values)
					{
						value6.transform.localEulerAngles = new Vector3(0f, 0f, (value - 1) * -72);
					}
					backgroundRotationRoot.localEulerAngles = new Vector3(0f, 0f, (value - 1) * 72);
					basicGroup.alpha = 1f;
					nonBasicGroup.alpha = 0f;
					_showingBasicRing = true;
				}
				else
				{
					if (nonBasicManaSprites.TryGetValue(config.LeftColor, out var value2))
					{
						nonBasicLeftColor.sprite = value2;
					}
					if (nonBasicManaSprites.TryGetValue(config.RightColor, out value2))
					{
						nonBasicRightColor.sprite = value2;
					}
					basicGroup.alpha = 0f;
					nonBasicGroup.alpha = 1f;
					_showingBasicRing = false;
				}
			}
			else
			{
				_nonBasicTween?.Complete(withCallbacks: true);
				if (config.BasicRingOrder.HasValue)
				{
					if (!_showingBasicRing)
					{
						basicGroup.alpha = 1f;
						nonBasicGroup.alpha = 0f;
						_showingBasicRing = true;
					}
					int value3 = config.BasicRingOrder.Value;
					foreach (Transform value7 in backgroundManaList.Values)
					{
						value7.transform.localEulerAngles = new Vector3(0f, 0f, (value3 - 1 - num) * -72);
					}
					backgroundRotationRoot.localEulerAngles = new Vector3(0f, 0f, (value3 - 1 - num) * 72);
					foreach (Transform value8 in backgroundManaList.Values)
					{
						value8.transform.DOComplete();
						value8.transform.DOLocalRotate(new Vector3(0f, 0f, num * -72), 0.2f).SetUpdate(isIndependentUpdate: true).SetRelative();
					}
					backgroundRotationRoot.DOComplete();
					backgroundRotationRoot.DOLocalRotate(new Vector3(0f, 0f, num * 72), 0.2f).SetUpdate(isIndependentUpdate: true).SetRelative();
				}
				else if (_showingBasicRing)
				{
					_nonBasicTween = DOTween.Sequence().Append(basicGroup.DOFade(0f, 0.2f)).Append(nonBasicGroup.DOFade(1f, 0.2f))
						.SetUpdate(isIndependentUpdate: true);
					if (nonBasicManaSprites.TryGetValue(config.LeftColor, out var value4))
					{
						nonBasicLeftColor.sprite = value4;
					}
					if (nonBasicManaSprites.TryGetValue(config.RightColor, out value4))
					{
						nonBasicRightColor.sprite = value4;
					}
					_showingBasicRing = false;
				}
				else
				{
					_nonBasicTween = DOTween.Sequence().Join(nonBasicLeftColor.DOFade(0f, 0.2f)).Join(nonBasicRightColor.DOFade(0f, 0.2f))
						.AppendCallback(() =>
						{
							if (nonBasicManaSprites.TryGetValue(config.LeftColor, out var value5))
							{
								nonBasicLeftColor.sprite = value5;
							}
							if (nonBasicManaSprites.TryGetValue(config.RightColor, out value5))
							{
								nonBasicRightColor.sprite = value5;
							}
						})
						.Append(nonBasicLeftColor.DOFade(1f, 0.2f))
						.Join(nonBasicRightColor.DOFade(1f, 0.2f))
						.SetUpdate(isIndependentUpdate: true);
				}
				characterSetupRoot.DOKill();
				characterSetupRoot.alpha = 0f;
				characterSetupRoot.DOFade(1f, 0.2f).SetDelay(0.4f).SetUpdate(isIndependentUpdate: true);
			}
			mainStandPic.sprite = standPicList[_player.Id];
			mainStandPicShadow.sprite = standPicList[_player.Id];
			_typeCandidate = null;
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
			int? unlockLevel = config.UnlockLevel;
			bool flag = !unlockLevel.HasValue || unlockLevel > Singleton<GameMaster>.Instance.CurrentProfileLevel;
			if ((bool)characterHintIcon)
			{
				if (!_hintIconDefaultsCached)
				{
					_hintIconDefaultScale = characterHintIcon.localScale;
					_hintIconDefaultY = characterHintIcon.localPosition.y;
					_hintIconDefaultsCached = true;
				}
				characterHintIcon.gameObject.SetActive(flag);
				if (flag)
				{
					_hintIconSeq?.Kill();
					characterHintIcon.localScale = Vector3.one;
					characterHintIcon.localPosition = new Vector3(characterHintIcon.localPosition.x, _hintIconDefaultY + 400f, characterHintIcon.localPosition.z);
					_hintIconSeq = DOTween.Sequence();
					_hintIconSeq.Insert(0f, characterHintIcon.DOLocalMoveY(_hintIconDefaultY, 0.6f).SetEase(Ease.OutBounce));
					_hintIconSeq.Insert(0f, characterHintIcon.DOScale(_hintIconDefaultScale * 1.3f, 0.3f).SetEase(Ease.OutQuad));
					_hintIconSeq.Insert(0.3f, characterHintIcon.DOScale(_hintIconDefaultScale * 0.85f, 0.2f).SetEase(Ease.InQuad));
					_hintIconSeq.Insert(0.5f, characterHintIcon.DOScale(_hintIconDefaultScale, 0.2f).SetEase(Ease.OutQuad));
					_hintIconSeq.SetUpdate(isIndependentUpdate: true);
				}
			}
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
				difficultyGroups[index].FadeIn(1000f, 0.3f);
				difficultyGroups[_difficultyIndex].FadeOut(-1000f, 0.3f);
			}
			else
			{
				difficultyGroups[index].FadeIn(-1000f, 0.3f);
				difficultyGroups[_difficultyIndex].FadeOut(1000f, 0.3f);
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
				characterHintRoot.SetActive(value: true);
				characterHint.gameObject.SetActive(value: true);
				characterHint.text = "StartGame.NotReadyHint".Localize();
				interactable = false;
			}
			else if (unlockLevel > Singleton<GameMaster>.Instance.CurrentProfileLevel)
			{
				characterHintRoot.SetActive(value: true);
				characterHint.gameObject.SetActive(value: true);
				characterHint.text = string.Format("StartGame.IsLockHint".Localize(), unlockLevel);
				interactable = false;
			}
			else
			{
				characterHintRoot.SetActive(value: false);
				characterHint.gameObject.SetActive(value: false);
			}
			characterConfirmButton.interactable = interactable;
		}
	}

	private void RefreshDifficultyConfirm()
	{
		int num;
		if (gameModeSwitch.IsOn)
		{
			if (_player is Reimu)
			{
			}
			num = 0;
		}
		else
		{
			num = ((!_isDifficultyLock) ? 1 : 0);
		}
		bool flag = (byte)num != 0;
		_confirmTooltip.enabled = !flag;
		difficultyConfirmButton.interactable = flag;
		if (gameModeSwitch.IsOn && _player is Reimu)
		{
			_confirmTooltip.SetWithGeneralKey("Explain.Title", "StartGame.StoryModeNotReady");
		}
		if (gameModeSwitch.IsOn && !(_player is Reimu))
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

	private void ConfirmSelectCharacter()
	{
		GameRunRecordSaveData gameRunRecordSaveData = GameMaster.GetGameRunHistory().LastOrDefault();
		PuzzleFlag key;
		PuzzleToggleWidget value;
		if (gameRunRecordSaveData != null)
		{
			if (gameRunRecordSaveData.Player == "Reimu" && _player is Reimu)
			{
				gameModeSwitch.IsOn = gameRunRecordSaveData.Mode != GameMode.StoryMode && false;
			}
			SelectDifficulty((int)gameRunRecordSaveData.Difficulty, immediate: true);
			foreach (KeyValuePair<PuzzleFlag, PuzzleToggleWidget> puzzleToggle in _puzzleToggles)
			{
				puzzleToggle.Deconstruct(out key, out value);
				PuzzleFlag puzzleFlag = key;
				PuzzleToggleWidget puzzleToggleWidget = value;
				puzzleToggleWidget.toggle.isOn = !puzzleToggleWidget.IsLock && gameRunRecordSaveData.Puzzles.HasFlag(puzzleFlag);
			}
		}
		else
		{
			gameModeSwitch.IsOn = !(_player is Reimu) && false;
			SelectDifficulty(1, immediate: true);
			foreach (KeyValuePair<PuzzleFlag, PuzzleToggleWidget> puzzleToggle2 in _puzzleToggles)
			{
				puzzleToggle2.Deconstruct(out key, out value);
				value.toggle.isOn = false;
			}
		}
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
			GamepadNavigationManager.RefreshSelection();
		}).SetUpdate(isIndependentUpdate: true).SetTarget(characterPanelRoot);
	}
}
