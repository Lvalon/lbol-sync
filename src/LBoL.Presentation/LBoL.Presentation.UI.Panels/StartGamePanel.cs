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
using LBoL.Core.Helpers;
using LBoL.Core.Units;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;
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

	[Header("主面板组件引用")]
	[SerializeField]
	private Button returnButton;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private GameObject characterPanel;

	[SerializeField]
	private GameObject characterSelectPanel;

	[SerializeField]
	private CharacterButtonWidget characterSelectButtonTemplate;

	[SerializeField]
	private GameObject difficultyPanel;

	[SerializeField]
	private GameObject standPicPanel;

	[SerializeField]
	private Image standPic;

	[SerializeField]
	private Image standPicShadow;

	[SerializeField]
	private DeckWidget deckWidget;

	[SerializeField]
	private Button deckReturnButton;

	[SerializeField]
	private TextMeshProUGUI playerNameText;

	[SerializeField]
	private TextMeshProUGUI playerSubNameText;

	[SerializeField]
	private GameObject skillLayout;

	[SerializeField]
	private StartSetupWidget skillWidgetPrefab;

	[SerializeField]
	private BeginningStatusWidget beginningStatusPanel;

	[SerializeField]
	private Transform backgroundManaPanel;

	[SerializeField]
	private AssociationList<ManaColor, Transform> backgroundManaList;

	[SerializeField]
	private SwitchWidget gameModeSwitch;

	[SerializeField]
	private Button characterLeftButton;

	[SerializeField]
	private Button characterRightButton;

	[FormerlySerializedAs("notReadyHint")]
	[SerializeField]
	private TextMeshProUGUI characterHint;

	[SerializeField]
	private GameObject replayOpeningButton;

	[SerializeField]
	[Header("难度面板组件引用")]
	private Button difficultyLeftButton;

	[SerializeField]
	private Button difficultyRightButton;

	[SerializeField]
	private DifficultyGroup[] difficultyGroups;

	[SerializeField]
	private List<TextMeshProUGUI> difficultyText;

	[SerializeField]
	private Button difficultyConfirmButton;

	[Header("种子设定面板组件引用")]
	[SerializeField]
	private Button seedPanelButton;

	[SerializeField]
	private Button seedConfirmButton;

	[SerializeField]
	private Button seedCancelButton;

	[SerializeField]
	private TextMeshProUGUI seedText;

	[SerializeField]
	private TMP_InputField seedInputText;

	[SerializeField]
	private TextMeshProUGUI seedTipText;

	[SerializeField]
	private GameObject seedPanelRoot;

	[SerializeField]
	private GameObject seedTextRoot;

	[SerializeField]
	[Header("资源引用")]
	private List<Sprite> standPicList;

	[SerializeField]
	private Sprite lockedHeadPic;

	[SerializeField]
	private AssociationList<string, Sprite> headPicList;

	private static readonly GameDifficulty[] Difficulties = EnumHelper<GameDifficulty>.GetValues();

	private int _playerIndex;

	private PlayerUnit _player;

	private PlayerUnit[] _players;

	private int _difficultyIndex = 1;

	private GameDifficulty _selectedDifficulty;

	private int _typeCandidateIndex;

	private int _currentPhase = 1;

	private TypeCandidate _typeCandidate;

	private TypeCandidate[] _typeCandidates;

	private readonly List<Button> _skillButtons = new List<Button>();

	private readonly Dictionary<PlayerUnitConfig, CharacterButtonWidget> _playerButtons = new Dictionary<PlayerUnitConfig, CharacterButtonWidget>();

	private CanvasGroup _characterCanvasGroup;

	private CanvasGroup _difficultyCanvasGroup;

	private Stage[] _stages;

	private Type _debutAdventure;

	private static readonly int Phase2 = Animator.StringToHash("Phase2");

	private static readonly int Phase3 = Animator.StringToHash("Phase3");

	private static readonly int Phase3Return = Animator.StringToHash("Phase3Return");

	private static readonly int Phase2Return = Animator.StringToHash("Phase2Return");

	private SimpleTooltipSource _modeTooltip;

	private SimpleTooltipSource _confirmTooltip;

	private SimpleTooltipSource _difficultyNeedUnlockConfirmTooltip;

	private string _seedString;

	private float tweenTime = 0.3f;

	private float tweenMoveX = 1000f;

	public void Awake()
	{
		skillWidgetPrefab.gameObject.SetActive(value: false);
		deckWidget.Init();
		deckWidget.gameObject.SetActive(value: false);
		characterHint.gameObject.SetActive(value: false);
		seedPanelRoot.SetActive(value: false);
		seedTextRoot.SetActive(value: false);
		_characterCanvasGroup = characterPanel.GetOrAddComponent<CanvasGroup>();
		_difficultyCanvasGroup = difficultyPanel.GetOrAddComponent<CanvasGroup>();
		_modeTooltip = SimpleTooltipSource.CreateWithGeneralKey(gameModeSwitch.gameObject, "StartGame.StoryMode", "StartGame.StoryDescription").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		_confirmTooltip = SimpleTooltipSource.CreateWithGeneralKey(confirmButton.gameObject, "Explain.Title", "StartGame.NoStoryMode").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		_difficultyNeedUnlockConfirmTooltip = SimpleTooltipSource.CreateWithGeneralKey(difficultyConfirmButton.gameObject, "StartGame.NeedClear").WithPosition(TooltipDirection.Top, TooltipAlignment.Center);
		_players = LBoL.Core.Library.GetSelectablePlayers();
		for (int i = 0; i < 2; i++)
		{
			int index = i;
			StartSetupWidget startSetupWidget = UnityEngine.Object.Instantiate(skillWidgetPrefab, skillLayout.transform);
			Button component = startSetupWidget.GetComponent<Button>();
			component.onClick.AddListener(() =>
			{
				SelectType(index);
			});
			_skillButtons.Add(component);
			startSetupWidget.DeckButton.onClick.AddListener(() =>
			{
				deckWidget.Clear();
				switch (index)
				{
				case 0:
				{
					foreach (string item in _player.Config.DeckA)
					{
						Card card2 = LBoL.Core.Library.CreateCard(item);
						deckWidget.AddCardWidget(card2);
					}
					string t2 = _player.ShortName + "Game.Deck".Localize() + "A";
					deckWidget.SetTitle(t2, "Cards.Show".Localize());
					break;
				}
				case 1:
				{
					foreach (string item2 in _player.Config.DeckB)
					{
						Card card = LBoL.Core.Library.CreateCard(item2);
						deckWidget.AddCardWidget(card);
					}
					string t = _player.ShortName + "Game.Deck".Localize() + "B";
					deckWidget.SetTitle(t, "Cards.Show".Localize());
					break;
				}
				}
				CanvasGroup component2 = deckWidget.GetComponent<CanvasGroup>();
				component2.DOKill();
				component2.DOFade(1f, 0.4f).From(0f);
				deckWidget.gameObject.SetActive(value: true);
				deckReturnButton.interactable = true;
			});
		}
		foreach (PlayerUnitConfig config in PlayerUnitConfig.AllConfig())
		{
			CharacterButtonWidget characterButtonWidget = UnityEngine.Object.Instantiate(characterSelectButtonTemplate, characterSelectPanel.transform);
			_playerButtons.Add(config, characterButtonWidget);
			if (_players.Select((PlayerUnit player) => player.Config.Id).Contains(config.Id))
			{
				characterButtonWidget.GetComponent<Button>().onClick.AddListener(() =>
				{
					SelectPlayer(CollectionsExtensions.IndexOf(_players.Select((PlayerUnit player) => player.Config.Id).ToArray(), config.Id));
					GetComponent<Animator>().SetTrigger(Phase2);
					AnimationClip[] animationClips = GetComponent<Animator>().runtimeAnimatorController.animationClips;
					float delay = 1f;
					AnimationClip[] array = animationClips;
					foreach (AnimationClip animationClip in array)
					{
						if (animationClip.name == "StartPanelPhase2Entry")
						{
							delay = animationClip.length;
						}
					}
					backgroundManaPanel.DOKill();
					backgroundManaPanel.DORotate(new Vector3(0f, 0f, -90f), 4f).From(Vector3.zero).SetLoops(-1, LoopType.Incremental)
						.SetEase(Ease.Linear)
						.SetDelay(delay)
						.SetLink(backgroundManaPanel.gameObject)
						.SetUpdate(isIndependentUpdate: true);
					foreach (KeyValuePair<ManaColor, Transform> backgroundMana in backgroundManaList)
					{
						backgroundMana.Value.DOKill();
						backgroundMana.Value.DOLocalRotate(new Vector3(0f, 0f, 90f), 4f).From(Vector3.zero).SetLoops(-1, LoopType.Incremental)
							.SetEase(Ease.Linear)
							.SetDelay(delay)
							.SetUpdate(isIndependentUpdate: true)
							.SetLink(backgroundMana.Value.gameObject);
					}
					_currentPhase = 2;
				});
				characterButtonWidget.GetComponent<Image>().sprite = (headPicList.TryGetValue(config.Id, out var value) ? value : lockedHeadPic);
			}
			else
			{
				characterButtonWidget.GetComponent<Image>().sprite = lockedHeadPic;
			}
		}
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
		returnButton.onClick.AddListener(() =>
		{
			switch (_currentPhase)
			{
			case 1:
				if (GetComponent<Animator>().GetCurrentAnimatorStateInfo(0).IsName("Phase1"))
				{
					Hide();
				}
				break;
			case 2:
				backgroundManaPanel.DORewind();
				foreach (KeyValuePair<ManaColor, Transform> backgroundMana2 in backgroundManaList)
				{
					backgroundMana2.Value.DORewind();
					backgroundMana2.Value.gameObject.SetActive(value: true);
				}
				_currentPhase = 1;
				GetComponent<Animator>().SetTrigger(Phase2Return);
				break;
			case 3:
				_currentPhase = 2;
				GetComponent<Animator>().SetTrigger(Phase3Return);
				break;
			}
		});
		deckReturnButton.onClick.AddListener(() =>
		{
			deckReturnButton.interactable = false;
			CanvasGroup component2 = deckWidget.GetComponent<CanvasGroup>();
			component2.DOKill();
			TweenerCore<float, float, FloatOptions> tweenerCore = component2.DOFade(0f, 0.4f).SetUpdate(isIndependentUpdate: true).From(1f);
			tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, (TweenCallback)(() =>
			{
				deckWidget.gameObject.SetActive(value: false);
			}));
		});
		confirmButton.onClick.AddListener(() =>
		{
			SelectDifficulty(1, immediate: true);
			GetComponent<Animator>().SetTrigger(Phase3);
			_currentPhase = 3;
		});
		difficultyConfirmButton.onClick.AddListener(() =>
		{
			PlayerUnit playerUnit = LBoL.Core.Library.CreatePlayerUnit(_player.GetType());
			playerUnit.SetUs(_typeCandidate.Us);
			ulong result;
			if (_seedString == null)
			{
				GameMaster.StartGame(_selectedDifficulty, playerUnit, _typeCandidate.Exhibit, null, _typeCandidate.Deck, _stages, _debutAdventure, (!gameModeSwitch.IsOn) ? GameMode.FreeMode : GameMode.StoryMode);
			}
			else if (RandomGen.TryParseSeed(_seedString, out result))
			{
				GameMaster.StartGame(result, _selectedDifficulty, playerUnit, _typeCandidate.Exhibit, null, _typeCandidate.Deck, _stages, _debutAdventure, (!gameModeSwitch.IsOn) ? GameMode.FreeMode : GameMode.StoryMode);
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
			RefreshConfirm();
		});
		seedCancelButton.onClick.AddListener(() =>
		{
			seedPanelRoot.GetComponent<CanvasGroup>().DOFade(0f, 0.2f).From(1f)
				.OnComplete(() =>
				{
					seedPanelRoot.SetActive(value: false);
				})
				.SetUpdate(isIndependentUpdate: true);
			seedInputText.text = "";
		});
		seedConfirmButton.onClick.AddListener(() =>
		{
			ulong result;
			if (seedInputText.text == "")
			{
				_seedString = null;
				seedTextRoot.SetActive(value: false);
				seedCancelButton.onClick.Invoke();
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
				seedTextRoot.SetActive(value: true);
				seedText.text = seedInputText.text;
				seedCancelButton.onClick.Invoke();
			}
		});
		SelectPlayer(-1);
		SelectDifficulty(1, immediate: true);
	}

	public override void OnLocaleChanged()
	{
		base.OnLocaleChanged();
		for (int i = 0; i < 4; i++)
		{
			difficultyText[i].text = ("Tooltip.Difficulty" + Difficulties[i].ToString() + ".Description").Localize();
		}
	}

	void IInputActionHandler.OnConfirm()
	{
		if (_currentPhase == 2 && confirmButton.interactable)
		{
			confirmButton.onClick.Invoke();
		}
		else if (_currentPhase == 3 && difficultyConfirmButton.interactable)
		{
			difficultyConfirmButton.onClick.Invoke();
		}
	}

	void IInputActionHandler.OnCancel()
	{
		if (seedPanelRoot.gameObject.activeSelf)
		{
			seedCancelButton.onClick.Invoke();
		}
		else if (deckWidget.gameObject.activeSelf)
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
		if (_currentPhase == 2)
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
		else if (_currentPhase == 3)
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

	private void SetCharacterSelectPosition()
	{
		foreach (var (playerUnitConfig2, characterButtonWidget2) in _playerButtons)
		{
			characterButtonWidget2.gameObject.SetActive(value: true);
			characterButtonWidget2.gameObject.GetComponent<Image>().DOFade(1f, 0.2f).From(0f);
			List<ManaColor> list = new List<ManaColor>();
			foreach (ManaColor key in backgroundManaList.Keys)
			{
				if (playerUnitConfig2.InitialMana.HasColor(key))
				{
					list.Add(key);
				}
			}
			Vector3 normalized = (backgroundManaList[list[1]].position - backgroundManaList[list[0]].position).normalized;
			float num = Vector3.Distance(backgroundManaList[list[1]].position, backgroundManaList[list[0]].position);
			characterButtonWidget2.transform.position = normalized * (num * 0.5f) + backgroundManaList[list[0]].position;
		}
	}

	private void SelectPlayer(int index)
	{
		if (gameModeSwitch.IsOn)
		{
			gameModeSwitch.IsOn = false;
		}
		characterLeftButton.interactable = index > 0;
		characterRightButton.interactable = index < _players.Length - 1;
		if (index == -1)
		{
			_playerIndex = index;
			_player = null;
			playerNameText.text = "";
			playerSubNameText.text = "";
			_typeCandidate = null;
			_typeCandidates = null;
			foreach (Button skillButton in _skillButtons)
			{
				skillButton.gameObject.SetActive(value: false);
			}
			SelectType(-1);
			{
				foreach (KeyValuePair<ManaColor, Transform> backgroundMana in backgroundManaList)
				{
					backgroundMana.Value.gameObject.SetActive(value: true);
				}
				return;
			}
		}
		_playerIndex = index;
		RefreshConfirm();
		standPic.sprite = standPicList[index];
		standPicShadow.sprite = standPicList[index];
		standPicPanel.GetComponent<RectTransform>().DOAnchorPos(Vector2.zero, 0.4f).From(new Vector2(1000f, 0f))
			.SetUpdate(isIndependentUpdate: true);
		standPicShadow.GetComponent<RectTransform>().DOAnchorPos(new Vector2(200f, 0f), 0.3f).From(Vector2.zero)
			.SetUpdate(isIndependentUpdate: true)
			.SetDelay(0.3f);
		_player = _players[index];
		playerNameText.text = _player.Name;
		playerSubNameText.text = _player.Title;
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
		foreach (Button skillButton2 in _skillButtons)
		{
			skillButton2.gameObject.SetActive(value: false);
		}
		foreach (var (index2, typeCandidate) in _typeCandidates.WithIndices())
		{
			_skillButtons[index2].GetComponent<StartSetupWidget>().Set(typeCandidate.Us, typeCandidate.Exhibit);
			_skillButtons[index2].gameObject.SetActive(value: true);
		}
		SelectType(0);
		foreach (KeyValuePair<ManaColor, Transform> backgroundMana2 in backgroundManaList)
		{
			backgroundMana2.Value.gameObject.SetActive(_player.Config.InitialMana.HasColor(backgroundMana2.Key));
		}
	}

	private void SelectType(int index)
	{
		foreach (Button skillButton in _skillButtons)
		{
			skillButton.GetComponent<StartSetupWidget>().SelectThisSkill(active: false);
		}
		if (index == -1)
		{
			_typeCandidateIndex = index;
			_typeCandidate = null;
			return;
		}
		_typeCandidateIndex = index;
		_typeCandidate = _typeCandidates[index];
		_skillButtons[index].GetComponent<StartSetupWidget>().SelectThisSkill(active: true);
		PlayerUnitConfig config = _player.Config;
		ManaGroup initialMana = config.InitialMana;
		ManaColor? baseManaColor = _skillButtons[index].GetComponent<StartSetupWidget>().Exhibit.Config.BaseManaColor;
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
		beginningStatusPanel.Init(initialMana + manaGroup2, config.MaxHp, config.InitialMoney);
	}

	private void SelectDifficulty(int index, bool immediate = false)
	{
		if (_player != null)
		{
			GameDifficulty? highestDifficulty = Singleton<GameMaster>.Instance.CurrentProfile.GetHighestDifficulty(_player.Id);
			GameDifficulty? highestPerfectDifficulty = Singleton<GameMaster>.Instance.CurrentProfile.GetHighestPerfectDifficulty(_player.Id);
			DifficultyGroup difficultyGroup = difficultyGroups[index];
			if (index >= 2)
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
					difficultyConfirmButton.interactable = false;
					_difficultyNeedUnlockConfirmTooltip.enabled = true;
					difficultyGroup.SetLocked(locked: true);
				}
				else
				{
					difficultyConfirmButton.interactable = true;
					_difficultyNeedUnlockConfirmTooltip.enabled = false;
					difficultyGroup.SetLocked(locked: false);
				}
			}
			else
			{
				difficultyConfirmButton.interactable = true;
				_difficultyNeedUnlockConfirmTooltip.enabled = false;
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
				var (num, _) = item;
				item.elem.SetDifficultyActive(num == index);
			}
		}
		else
		{
			AudioManager.PlayUi("Slide");
			foreach (var item2 in difficultyGroups.WithIndices())
			{
				var (num2, _) = item2;
				item2.elem.SetDifficultyActive(num2 == index || num2 == _difficultyIndex);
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
	}

	private void RefreshConfirm()
	{
		int? unlockLevel = _players[_playerIndex].Config.UnlockLevel;
		bool flag = true;
		if (!unlockLevel.HasValue)
		{
			characterHint.gameObject.SetActive(value: true);
			characterHint.text = ((_playerIndex == 2) ? "StartGame.SakuyaHint".Localize() : "StartGame.NotReadyHint".Localize());
			flag = false;
		}
		else if (unlockLevel > Singleton<GameMaster>.Instance.CurrentProfileLevel)
		{
			characterHint.gameObject.SetActive(value: true);
			characterHint.text = string.Format("StartGame.IsLockHint".Localize(), unlockLevel);
			flag = false;
		}
		else
		{
			characterHint.gameObject.SetActive(value: false);
		}
		confirmButton.interactable = flag && !gameModeSwitch.IsOn;
		_confirmTooltip.enabled = gameModeSwitch.IsOn;
	}

	private bool IsCharacterActive(int index)
	{
		return _players[index].Config.UnlockLevel.HasValue;
	}

	protected override void OnShowing(StartGameData data)
	{
		_stages = data.StagesCreateFunc();
		_seedString = null;
		_debutAdventure = data.DebutAdventure;
		difficultyPanel.SetActive(value: false);
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.StartGame);
		replayOpeningButton.gameObject.SetActive(Singleton<GameMaster>.Instance.CurrentProfile?.OpeningPlayed ?? false);
		UiManager.PushActionHandler(this);
		foreach (var item in _playerButtons.Values.WithIndices())
		{
			var (index, _) = item;
			item.elem.Interactable = IsCharacterActive(index);
		}
	}

	protected override void OnShown()
	{
		GetComponent<Animator>().Play("Phase1Anim");
		AnimationClip[] animationClips = GetComponent<Animator>().runtimeAnimatorController.animationClips;
		float num = 1f;
		AnimationClip[] array = animationClips;
		foreach (AnimationClip animationClip in array)
		{
			if (animationClip.name == "StartPanelPhase1Entry")
			{
				num = animationClip.length;
			}
		}
		TweenerCore<float, float, FloatOptions> tweenerCore = characterSelectPanel.GetComponent<CanvasGroup>().DOFade(1f, 0f).SetDelay(num - 0.2f)
			.SetUpdate(isIndependentUpdate: true);
		tweenerCore.onComplete = (TweenCallback)Delegate.Combine(tweenerCore.onComplete, new TweenCallback(SetCharacterSelectPosition));
	}

	protected override void OnHiding()
	{
		UiManager.PopActionHandler(this);
	}

	protected override void OnHided()
	{
		_currentPhase = 1;
		SelectPlayer(-1);
		backgroundManaPanel.DORewind();
		foreach (KeyValuePair<ManaColor, Transform> backgroundMana in backgroundManaList)
		{
			backgroundMana.Value.DORewind();
		}
		foreach (KeyValuePair<PlayerUnitConfig, CharacterButtonWidget> playerButton in _playerButtons)
		{
			playerButton.Value.gameObject.SetActive(value: false);
		}
		_stages = null;
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Idle);
	}

	public void UI_ReplayOpening()
	{
		VnPanel panel = UiManager.GetPanel<VnPanel>();
		panel.ResetComic();
		panel.RunDialog("Opening", new MemoryVariableStore(), new Yarn.Library());
	}

	public void UI_SetSeed()
	{
		seedPanelRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f)
			.SetUpdate(isIndependentUpdate: true);
		seedPanelRoot.SetActive(value: true);
	}
}
