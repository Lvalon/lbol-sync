using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.SaveData;
using LBoL.Core.Stations;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Stages.NormalStages;
using LBoL.Presentation.Effect;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using LBoL.Presentation.Units;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SystemBoard : UiPanel
{
	[Header("Exhibit")]
	public RectTransform exhibitPanel;

	[SerializeField]
	private Button pageLeft;

	[SerializeField]
	private Button pageRight;

	[SerializeField]
	private ExhibitWidget exhibitTemplate;

	[SerializeField]
	private ScrollRect scrollRect;

	[SerializeField]
	private float pageRollLength;

	[SerializeField]
	private Vector2 cellSize;

	[SerializeField]
	private Vector2 spacing;

	[SerializeField]
	private Vector2 padding;

	[SerializeField]
	private RectTransform hintRect;

	private readonly List<ExhibitWidget> _exhibitWidgets = new List<ExhibitWidget>();

	public List<ExhibitWidget> sortedExhibitWidgets = new List<ExhibitWidget>();

	private Dictionary<ExhibitWidget, float> _losingExhibitWidgets = new Dictionary<ExhibitWidget, float>();

	private GameEntity _losingSource;

	private const float LoseExhibitInterval = 0.1f;

	[Header("JadeBox")]
	public RectTransform jadeBoxHint;

	private bool _showJadeBoxPanel;

	private float _pointerX;

	private float _pointerY;

	private float _screenScale = 1f;

	private int _hp;

	private int _maxHp;

	private int _money;

	private bool _isEnterNextStage;

	private SimpleTooltipSource _characterTs;

	private SimpleTooltipSource _hpTs;

	private SimpleTooltipSource _moneyTs;

	private SimpleTooltipSource _difficultyTs;

	private SimpleTooltipSource _puzzleTs;

	private SimpleTooltipSource _stageTs;

	private SimpleTooltipSource _levelTs;

	private IList<string> _numbers;

	private readonly List<BaseManaWidget> _baseManaWidgets = new List<BaseManaWidget>();

	private readonly List<BaseManaWidget> _extraTurnManaWidgets = new List<BaseManaWidget>();

	private bool _hasMoneyGainVisual;

	private float _moneyGainDelay = 0.8f;

	private const float ExplodeTime = 0.3f;

	private const float PauseTime = 0.2f;

	private const float AbsorbTime = 0.3f;

	private const float HeartRatio1 = 0.7f;

	private const float HeartRatio2 = 0.3f;

	private int _heartIndex = -1;

	private Sequence _copySeedSequence;

	private Sequence _saveHintSequence;

	[Header("DynamicValues")]
	[SerializeField]
	private GameObject hpObj;

	[SerializeField]
	private GameObject moneyObj;

	[SerializeField]
	private GameObject levelObj;

	[SerializeField]
	private TextMeshProUGUI hpValue;

	[SerializeField]
	private Image heartImage;

	[SerializeField]
	private List<Sprite> heartSprites;

	[SerializeField]
	private TextMeshProUGUI moneyValue;

	[SerializeField]
	private TextMeshProUGUI levelValue;

	[SerializeField]
	private GameObject stageObj;

	[SerializeField]
	private TextMeshProUGUI stageValue;

	[Header("Buttons")]
	[SerializeField]
	private Button mapButton;

	public Button deckButton;

	[SerializeField]
	private Button menuButton;

	[SerializeField]
	private TextMeshProUGUI deckSize;

	[SerializeField]
	private TextMeshProUGUI deckSizeGamepad;

	[Header("Infos")]
	[SerializeField]
	private GameObject characterRaycast;

	[SerializeField]
	private Image characterImage;

	[SerializeField]
	private Image difficultyImage;

	[SerializeField]
	private TextMeshProUGUI puzzleRankText;

	[SerializeField]
	private AssociationList<GameDifficulty, Sprite> difficultyTable;

	[SerializeField]
	private TextMeshProUGUI gameMode;

	[SerializeField]
	private TextMeshProUGUI gameVersion;

	[SerializeField]
	private Button gameSeedButton;

	[SerializeField]
	private TextMeshProUGUI gameSeed;

	[SerializeField]
	private TextMeshProUGUI copySeedHint;

	[SerializeField]
	private GameObject hintParent;

	[SerializeField]
	private TextMeshProUGUI hintTmp;

	[SerializeField]
	private Image hintCircle;

	[SerializeField]
	private BaseManaWidget baseManaTemplate;

	[SerializeField]
	private Transform baseManaContent;

	[SerializeField]
	private Transform baseManaParent;

	[SerializeField]
	private Transform extraManaParent;

	[SerializeField]
	private TextMeshProUGUI doremyLevel;

	[SerializeField]
	private TextMeshProUGUI battleStatusText;

	[SerializeField]
	private TextMeshProUGUI playingMod;

	public Vector2 ExhibitPanelShortSize { get; private set; }

	private RectTransform JadeBoxPanel => UiManager.GetPanel<TopMessagePanel>().jadeBoxPanel;

	private bool ShowJadeBoxPanel
	{
		get
		{
			return _showJadeBoxPanel;
		}
		set
		{
			_showJadeBoxPanel = value;
			UiManager.GetPanel<TopMessagePanel>().ShowJadeBoxPanel = value;
		}
	}

	public override PanelLayer Layer => PanelLayer.Base;

	private int HeartIndex
	{
		get
		{
			return _heartIndex;
		}
		set
		{
			if (_heartIndex != value)
			{
				_heartIndex = value;
				heartImage.sprite = heartSprites[_heartIndex];
			}
		}
	}

	public BattleStatus BattleStatus { get; set; }

	public void OnExhibitAdded(Exhibit exhibit, float delay)
	{
		ExhibitWidget newWidget = CreateExhibitWidget(exhibit);
		if (delay == 0f)
		{
			SortExhibits();
			GridExhibits();
			AudioManager.PlayUi("ExhibitGet");
			return;
		}
		newWidget.GetComponent<CanvasGroup>().alpha = 0f;
		SortExhibits();
		int num = sortedExhibitWidgets.IndexOf(newWidget);
		if (num != sortedExhibitWidgets.Count - 1)
		{
			for (int i = num + 1; i < sortedExhibitWidgets.Count; i++)
			{
				sortedExhibitWidgets[i].transform.DOLocalMoveX(cellSize.x + spacing.x, delay).SetRelative();
			}
		}
		newWidget.GetComponent<CanvasGroup>().DOFade(1f, 0f).SetDelay(delay)
			.OnComplete(() =>
			{
				AudioManager.PlayUi("ExhibitGet");
				newWidget.ShowObtained(instant: true);
				GridExhibits();
			});
	}

	public void OnExhibitRemoved(Exhibit exhibit)
	{
		ExhibitWidget exhibitWidget = FindExhibit(exhibit);
		if (exhibitWidget != null)
		{
			_exhibitWidgets.Remove(exhibitWidget);
			UnityEngine.Object.Destroy(exhibitWidget.gameObject);
		}
		SortExhibits();
		GridExhibits();
	}

	private void ResetExhibits(IEnumerable<Exhibit> exhibits)
	{
		_exhibitWidgets.Clear();
		scrollRect.content.DestroyChildren();
		foreach (Exhibit exhibit in exhibits)
		{
			CreateExhibitWidget(exhibit);
		}
		SortExhibits();
		GridExhibits();
	}

	private void SortExhibits()
	{
		sortedExhibitWidgets.Clear();
		_exhibitWidgets.ForEach((ExhibitWidget i) =>
		{
			sortedExhibitWidgets.Add(i);
		});
		List<ExhibitWidget> list = new List<ExhibitWidget>();
		int num = 0;
		int num2 = 0;
		foreach (ExhibitWidget sortedExhibitWidget in sortedExhibitWidgets)
		{
			if (sortedExhibitWidget.Exhibit.Config.Rarity == Rarity.Mythic)
			{
				list.Insert(num2++, sortedExhibitWidget);
				num++;
			}
			else if (sortedExhibitWidget.Exhibit.Config.Rarity == Rarity.Shining)
			{
				list.Insert(num++, sortedExhibitWidget);
			}
			else
			{
				list.Add(sortedExhibitWidget);
			}
		}
		sortedExhibitWidgets = list;
	}

	private void GridExhibits()
	{
		for (int i = 0; i < sortedExhibitWidgets.Count; i++)
		{
			RectTransform component = sortedExhibitWidgets[i].GetComponent<RectTransform>();
			component.anchorMin = new Vector2(0f, 0.5f);
			component.anchorMax = new Vector2(0f, 0.5f);
			component.pivot = new Vector2(0f, 0.5f);
			component.sizeDelta = cellSize;
			component.anchoredPosition = new Vector2(padding.x + (float)i * (cellSize.x + spacing.x), 0f);
		}
		scrollRect.content.sizeDelta = new Vector2(padding.x + (float)sortedExhibitWidgets.Count * (cellSize.x + spacing.x), 0f);
	}

	private ExhibitWidget CreateExhibitWidget(Exhibit exhibit)
	{
		ExhibitWidget widget = UnityEngine.Object.Instantiate(exhibitTemplate, scrollRect.content);
		RectTransform component = widget.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0.5f);
		component.anchorMax = new Vector2(0f, 0.5f);
		component.pivot = new Vector2(0f, 0.5f);
		component.sizeDelta = cellSize;
		widget.name = "Exhibit: " + exhibit.Id;
		widget.gameObject.SetActive(value: true);
		widget.Exhibit = exhibit;
		widget.ExhibitClicked += () =>
		{
			UiManager.GetPanel<ExhibitInfoPanel>().Show(widget.Exhibit);
		};
		widget.transform.position = NewExhibitWorldPosition(exhibit);
		widget.ShowBattleStatus = true;
		_exhibitWidgets.Add(widget);
		widget.GetComponentInChildren<Button>().gameObject.AddComponent<GamepadScrollRectItem>().DisableVertical = true;
		return widget;
	}

	public ExhibitWidget FindExhibit(Exhibit exhibit)
	{
		return _exhibitWidgets.FirstOrDefault((ExhibitWidget widget) => widget.Exhibit == exhibit);
	}

	private void PageLeftClicked()
	{
		scrollRect.content.anchoredPosition += new Vector2(pageRollLength, 0f);
	}

	private void PageRightClicked()
	{
		scrollRect.content.anchoredPosition -= new Vector2(pageRollLength, 0f);
	}

	public Vector3 NewExhibitWorldPosition(Exhibit newExhibit)
	{
		List<ExhibitWidget> list = sortedExhibitWidgets;
		if (_exhibitWidgets.Empty() || sortedExhibitWidgets.Empty())
		{
			return scrollRect.content.TransformPoint(new Vector2(padding.x, 0f));
		}
		Rarity rarity = newExhibit.Config.Rarity;
		if (rarity == Rarity.Shining || rarity == Rarity.Mythic)
		{
			int num = list.Count - 1;
			while (num >= 0)
			{
				if (list[num].Exhibit.Config.Rarity < newExhibit.Config.Rarity)
				{
					if (num == 0)
					{
						return scrollRect.content.TransformPoint(new Vector2(padding.x, 0f));
					}
					num--;
					continue;
				}
				RectTransform component = list[num].GetComponent<RectTransform>();
				return scrollRect.content.TransformPoint(component.localPosition + new Vector3(cellSize.x + spacing.x, 0f, 0f));
			}
		}
		RectTransform component2 = list.Last().GetComponent<RectTransform>();
		return scrollRect.content.TransformPoint(component2.localPosition + new Vector3(cellSize.x + spacing.x, 0f, 0f));
	}

	public void CreateExhibitGainVisual(Exhibit e, Vector3 from, float duration)
	{
		AudioManager.PlayUi("ExhibitChoose");
		ExhibitWidget widget = UnityEngine.Object.Instantiate(exhibitTemplate, UiManager.GetPanel<TooltipsLayer>().transform);
		widget.Exhibit = e;
		RectTransform component = widget.GetComponent<RectTransform>();
		component.anchorMin = new Vector2(0f, 0.5f);
		component.anchorMax = new Vector2(0f, 0.5f);
		component.pivot = new Vector2(0f, 0.5f);
		component.sizeDelta = cellSize;
		widget.transform.position = from;
		widget.ShowObtained();
		scrollRect.content.sizeDelta += new Vector2(cellSize.x + spacing.x, 0f);
		Rarity rarity = e.Config.Rarity;
		if (rarity == Rarity.Shining || rarity == Rarity.Mythic)
		{
			scrollRect.normalizedPosition = Vector2.zero;
		}
		else
		{
			scrollRect.normalizedPosition = Vector2.one;
		}
		if (duration != 0f)
		{
			Vector3 endValue = NewExhibitWorldPosition(e);
			widget.transform.DOMove(endValue, duration).SetEase(Ease.OutQuad).OnComplete(() =>
			{
				widget.gameObject.SetActive(value: false);
			});
		}
		widget.GetComponent<ExhibitTooltipSource>().enabled = false;
		UnityEngine.Object.Destroy(widget.gameObject, duration + 0.1f);
	}

	public IEnumerator LoseAllExhibits(IEnumerable<Exhibit> exhibits, GameEntity source)
	{
		List<Exhibit> list = exhibits.ToList();
		if (list.Count <= 0)
		{
			yield break;
		}
		foreach (var (num, exhibit) in list.WithIndices())
		{
			if (num == 0)
			{
				AudioManager.PlayUi("ExhibitChoose");
			}
			ExhibitWidget exhibitWidget = FindExhibit(exhibit);
			if (source is StatusEffect { Owner: not null })
			{
				_losingSource = source;
				_losingExhibitWidgets.Add(exhibitWidget, (float)num * 0.1f);
			}
			else
			{
				UnityEngine.Object.Destroy(exhibitWidget.gameObject);
			}
		}
		yield return new WaitForSeconds(1f + 0.1f * (float)list.Count);
	}

	public RectTransform GetRectForHint()
	{
		return hintRect;
	}

	public void UI_OpenJadeBoxPanel()
	{
		ShowJadeBoxPanel = true;
	}

	public void UI_SwitchJadeBoxPanel(bool value)
	{
		ShowJadeBoxPanel = value;
	}

	private bool MouseInArea(RectTransform area)
	{
		Vector2 anchoredPosition = area.anchoredPosition;
		Vector2 sizeDelta = area.sizeDelta;
		if (anchoredPosition.x < _pointerX && anchoredPosition.y < _pointerY && _pointerX < anchoredPosition.x + sizeDelta.x)
		{
			return _pointerY < anchoredPosition.y + sizeDelta.y;
		}
		return false;
	}

	public List<BaseManaWidget> GetNotLockedBaseManaWidgets()
	{
		return _baseManaWidgets.Where((BaseManaWidget widget) => !widget.IsLocked).ToList();
	}

	public List<BaseManaWidget> GetExtraTurnManaWidgets()
	{
		return _extraTurnManaWidgets.ToList();
	}

	private void Awake()
	{
		baseManaParent.DestroyChildren();
		extraManaParent.DestroyChildren();
		mapButton.onClick.AddListener(ToggleMapPanel);
		deckButton.onClick.AddListener(ShowBaseDeck);
		menuButton.onClick.AddListener(OnMenuClicked);
		_characterTs = SimpleTooltipSource.CreateDirect(characterRaycast, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_hpTs = SimpleTooltipSource.CreateDirect(hpObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_moneyTs = SimpleTooltipSource.CreateDirect(moneyObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_difficultyTs = SimpleTooltipSource.CreateDirect(difficultyImage.gameObject, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_puzzleTs = SimpleTooltipSource.CreateDirect(puzzleRankText.gameObject, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		_stageTs = SimpleTooltipSource.CreateDirect(stageObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		_levelTs = SimpleTooltipSource.CreateDirect(levelObj, "").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(mapButton.gameObject, "Map.Map").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(deckButton.gameObject, "Game.Deck").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithGeneralKey(menuButton.gameObject, "System.SystemMenu").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		SimpleTooltipSource.CreateWithTooltipKey(baseManaContent.gameObject, "BaseMana").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Min);
		InitialVersionAndSeed();
		doremyLevel.gameObject.SetActive(value: false);
		battleStatusText.gameObject.SetActive(value: false);
		ExhibitPanelShortSize = exhibitPanel.sizeDelta;
		pageLeft.onClick.AddListener(PageLeftClicked);
		pageRight.onClick.AddListener(PageRightClicked);
		jadeBoxHint.gameObject.SetActive(value: true);
		ShowJadeBoxPanel = false;
		playingMod.gameObject.SetActive(GameMaster.PlayingWithMod);
	}

	private void OnEnable()
	{
		GameMaster.SettingsChanged += SetGameMode;
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
		OnInputDeviceChanged(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
		Singleton<GamepadNavigationManager>.Instance.SetPlayBoardGroupActive(active: true);
	}

	private void OnDisable()
	{
		GameMaster.SettingsChanged -= SetGameMode;
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
		Singleton<GamepadNavigationManager>.Instance?.SetPlayBoardGroupActive(active: false);
	}

	public void Update()
	{
		float x;
		if (_losingExhibitWidgets.Count > 0 && _losingSource is StatusEffect { Owner: not null } statusEffect)
		{
			scrollRect.normalizedPosition = Vector2.zero;
			Transform exhibitTransform = GameDirector.GetUnit(statusEffect.Owner).EffectRoot.GetComponentInChildren<SeijaExhibitManager>().GetExhibitTransform("HolyGrailSe");
			foreach (ExhibitWidget item in (from pair in _losingExhibitWidgets
				where pair.Value < 0f
				select pair.Key).ToList())
			{
				item.transform.SetParent(GetComponent<RectTransform>(), worldPositionStays: true);
				item.ShowObtained();
				_exhibitWidgets.Remove(item);
				SortExhibits();
				GridExhibits();
				Vector3 cubic = item.transform.position - new Vector3(UnityEngine.Random.Range(-3, 3), UnityEngine.Random.Range(2, 4), 0f);
				item.gameObject.AddComponent<CubicBezierMoving>().Init(0.6f, cubic, exhibitTransform.transform, stp: true);
				_losingExhibitWidgets.Remove(item);
			}
			Dictionary<ExhibitWidget, float> dictionary = new Dictionary<ExhibitWidget, float>();
			foreach (KeyValuePair<ExhibitWidget, float> losingExhibitWidget in _losingExhibitWidgets)
			{
				losingExhibitWidget.Deconstruct(out var key, out x);
				ExhibitWidget key2 = key;
				dictionary.Add(key2, _losingExhibitWidgets[key2] - Time.deltaTime);
			}
			_losingExhibitWidgets = dictionary;
		}
		if (ShowJadeBoxPanel && Mouse.current != null)
		{
			Mouse.current.position.ReadValue().Deconstruct(out x, out var y);
			float num = x;
			float num2 = y;
			int width = Screen.width;
			if (Math.Abs(width - 3840) > 1)
			{
				_screenScale = 3840f / (float)width;
			}
			else
			{
				_screenScale = 1f;
			}
			_pointerX = num * _screenScale;
			_pointerY = num2 * _screenScale;
			if (!MouseInArea(jadeBoxHint) && !MouseInArea(JadeBoxPanel))
			{
				ShowJadeBoxPanel = false;
			}
		}
	}

	public override void OnLocaleChanged()
	{
		_numbers = "UI.Numbers".LocalizeStrings();
		GameRunController gameRun = GameRun;
		if (gameRun != null)
		{
			SetCharacter(GameRun.Player);
			SetStageLevel(gameRun.CurrentStage);
			SetLevel(gameRun.CurrentStation?.Level ?? 0);
			SetGameMode();
		}
		if (Battle != null)
		{
			RefreshBattleStatus();
		}
	}

	protected override void OnEnterGameRun()
	{
		HandleGameRunEvent(GameRun.StageEntered, (GameEventArgs _) =>
		{
			OnStageEntered();
		});
		HandleGameRunEvent(GameRun.BaseManaChanged, (GameEventArgs _) =>
		{
			SetBaseMana(GameRun.BaseMana);
		});
		SetTooltips();
		SetMaxHp(GameRun.Player.MaxHp);
		SetHp(GameRun.Player.Hp);
		SetHeart();
		SetMoney(GameRun.Money);
		SetBaseMana(GameRun.BaseMana);
		OnDeckChanged();
		SetCharacter(GameRun.Player);
		SetDifficulty();
		SetSeed();
		SetGameMode();
		SetStageLevel(GameRun.CurrentStage);
		ResetExhibits(GameRun.Player.Exhibits);
		UiManager.GetPanel<TopMessagePanel>().SetJadeBoxes(GameRun.JadeBoxes.ToList());
	}

	protected override void OnEnterBattle()
	{
		SetBaseManaLockStatus(Battle.LockedTurnMana);
		Battle.ActionViewer.Register<LockTurnManaAction>(ViewLockMana);
		Battle.ActionViewer.Register<UnlockTurnManaAction>(ViewUnlockMana);
		Battle.ActionViewer.Register<GainTurnManaAction>(ViewGainTurnMana);
		Battle.ActionViewer.Register<LoseTurnManaAction>(ViewLoseTurnMana);
	}

	protected override void OnLeaveBattle()
	{
		UnlockAllBaseManaWidgets();
		extraManaParent.DestroyChildren();
		_extraTurnManaWidgets.Clear();
		Battle.ActionViewer.Unregister<LockTurnManaAction>(ViewLockMana);
		Battle.ActionViewer.Unregister<UnlockTurnManaAction>(ViewUnlockMana);
		Battle.ActionViewer.Unregister<GainTurnManaAction>(ViewGainTurnMana);
		Battle.ActionViewer.Unregister<LoseTurnManaAction>(ViewLoseTurnMana);
	}

	private void OnStageEntered()
	{
		SetStageLevel(GameRun.CurrentStage);
		SetLevel(0);
	}

	private void SetStageLevel(Stage stage)
	{
		int index = 1;
		if (stage != null)
		{
			index = stage.Level;
		}
		string text2;
		string description;
		if (stage is FinalStage)
		{
			string text = "Tooltip.FinalStage";
			text2 = (text + ".Name").Localize();
			description = (text + ".Description").Localize();
		}
		else
		{
			string text = "Tooltip.Stage";
			text2 = string.Format((text + ".Name").Localize(), _numbers[index]);
			description = ((stage != null) ? string.Format((text + ".Description").Localize(), stage.Name) : (text + ".Description").Localize());
		}
		_stageTs.SetDirect(text2, description);
		stageValue.text = text2;
	}

	public void EnterStation(Station station)
	{
		SetLevel(station.Level);
	}

	private void SetBaseMana(ManaGroup baseMana)
	{
		baseManaParent.DestroyChildren();
		_baseManaWidgets.Clear();
		foreach (ManaColor item in baseMana.EnumerateComponents())
		{
			BaseManaWidget baseManaWidget = UnityEngine.Object.Instantiate(baseManaTemplate, baseManaParent);
			baseManaWidget.SetBaseMana(item);
			_baseManaWidgets.Add(baseManaWidget);
		}
	}

	private IEnumerator ViewLockMana(LockTurnManaAction action)
	{
		SetBaseManaLockStatus(Battle.LockedTurnMana);
		yield break;
	}

	private IEnumerator ViewUnlockMana(UnlockTurnManaAction action)
	{
		SetBaseManaLockStatus(Battle.LockedTurnMana);
		yield break;
	}

	private void SetBaseManaLockStatus(ManaGroup lockMana)
	{
		foreach (ManaColor color in ManaColors.Colors)
		{
			foreach (var item in _baseManaWidgets.Where((BaseManaWidget widget) => widget.ManaColor == color).WithIndices())
			{
				var (num, _) = item;
				item.elem.IsLocked = num < lockMana.GetValue(color);
			}
		}
	}

	private void UnlockAllBaseManaWidgets()
	{
		foreach (BaseManaWidget baseManaWidget in _baseManaWidgets)
		{
			baseManaWidget.IsLocked = false;
		}
	}

	private IEnumerator ViewGainTurnMana(GainTurnManaAction action)
	{
		SetExtraTurnMana(Battle.ExtraTurnMana);
		yield break;
	}

	private IEnumerator ViewLoseTurnMana(LoseTurnManaAction action)
	{
		SetExtraTurnMana(Battle.ExtraTurnMana);
		yield break;
	}

	private void SetExtraTurnMana(ManaGroup extraTurnMana)
	{
		foreach (ManaColor color in ManaColors.Colors)
		{
			BaseManaWidget baseManaWidget = _extraTurnManaWidgets.FirstOrDefault((BaseManaWidget widget) => widget.ManaColor == color);
			if (extraTurnMana.HasColor(color))
			{
				if ((bool)baseManaWidget)
				{
					baseManaWidget.SetBattleMana(color, extraTurnMana.GetValue(color));
					continue;
				}
				baseManaWidget = UnityEngine.Object.Instantiate(baseManaTemplate, extraManaParent);
				baseManaWidget.SetBattleMana(color, extraTurnMana.GetValue(color));
				_extraTurnManaWidgets.Add(baseManaWidget);
			}
			else if (baseManaWidget != null)
			{
				UnityEngine.Object.Destroy(baseManaWidget.gameObject);
				_extraTurnManaWidgets.Remove(baseManaWidget);
			}
		}
	}

	private void SetLevel(int level)
	{
		_levelTs.SetWithTooltipKeyAndArgs("Level", level);
		levelValue.text = _levelTs.Title;
	}

	private void SetTooltips()
	{
		_characterTs.SetWithTooltipKeyAndArgs("Character", GameRun.Player.Name);
		_hpTs.SetWithTooltipKeyAndArgs("Hp", GameRun.Player.Hp);
		_moneyTs.SetWithTooltipKeyAndArgs("Money", GameRun.Money);
		_difficultyTs.SetWithTooltipKey("Difficulty" + GameRun.Difficulty);
		_stageTs.SetWithTooltipKeyAndArgs("Stage", _numbers[GameRun.CurrentStage?.Index ?? 1]);
		_levelTs.SetWithTooltipKeyAndArgs("Level", GameRun.CurrentStage?.Level ?? 0);
		string text = "";
		int puzzleLevel = PuzzleFlags.GetPuzzleLevel(GameRun.Puzzles);
		foreach (var item2 in PuzzleFlags.EnumerateComponents(GameRun.Puzzles).WithIndices())
		{
			int item = item2.index;
			PuzzleFlagDisplayWord displayWord = PuzzleFlags.GetDisplayWord(item2.elem);
			text = text + _numbers[item + 1] + "UI.Divide".Localize() + displayWord.Description + "\n";
		}
		string title = string.Format("StartGame.Puzzles".Localize(), _numbers[puzzleLevel]);
		_puzzleTs.SetDirect(title, text);
	}

	public void CreateMoneyGainVisual(Vector3 from, int money, Transform parent, float duration = 1f)
	{
		AudioManager.PlayUi("MoneyAcquire");
		_moneyGainDelay = duration;
		_hasMoneyGainVisual = true;
		int num = money;
		int num2 = 0;
		int num3 = 0;
		while (num > 120)
		{
			num -= 100;
			num3++;
		}
		while (num > 8)
		{
			num -= 5;
			num2++;
		}
		RectTransform rectTransform = (RectTransform)moneyObj.transform;
		rectTransform.TransformPoint(rectTransform.rect.center);
		for (int i = 0; i < num; i++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.Money,
				TargetPosition = rectTransform.TransformPoint(rectTransform.rect.center)
			}, from, parent);
		}
		for (int j = 0; j < num2; j++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.BigMoney,
				TargetPosition = rectTransform.TransformPoint(rectTransform.rect.center)
			}, from, parent);
		}
		for (int k = 0; k < num3; k++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.SuperBigMoney,
				TargetPosition = rectTransform.TransformPoint(rectTransform.rect.center)
			}, from, parent);
		}
	}

	private void SetHp(int hp)
	{
		_hp = hp;
		hpValue.text = $"{_hp}/{_maxHp}";
	}

	private void SetMaxHp(int maxHp)
	{
		_maxHp = maxHp;
		hpValue.text = $"{_hp}/{_maxHp}";
	}

	private void SetMoney(int money)
	{
		_money = money;
		moneyValue.text = money.ToString();
	}

	public void OnHpChanged()
	{
		DOTween.Kill(hpValue, complete: true);
		DOTween.To(() => _hp, SetHp, GameRun.Player.Hp, 1f).SetTarget(hpValue).OnComplete(SetHeart);
		_hpTs.SetWithTooltipKeyAndArgs("Hp", GameRun.Player.Hp);
	}

	public void OnMaxHpChanged()
	{
		DOTween.Kill(hpValue, complete: true);
		DOTween.To(() => _hp, SetHp, GameRun.Player.Hp, 1f).SetTarget(hpValue).OnComplete(SetHeart);
		DOTween.To(() => _maxHp, SetMaxHp, GameRun.Player.MaxHp, 1f).SetTarget(hpValue);
		_hpTs.SetWithTooltipKeyAndArgs("Hp", GameRun.Player.Hp);
	}

	private void SetHeart()
	{
		float num = (float)_hp / (float)_maxHp;
		int num2 = ((num < 0.3f) ? 2 : ((num < 0.7f) ? 1 : 0));
		int heartIndex = num2;
		HeartIndex = heartIndex;
	}

	public void OnMoneyChanged()
	{
		DOTween.Kill(moneyValue, complete: true);
		TweenerCore<int, int, NoOptions> t = DOTween.To(() => _money, SetMoney, GameRun.Money, 1f).SetTarget(moneyValue);
		if (_hasMoneyGainVisual)
		{
			t.SetDelay(_moneyGainDelay);
		}
		_moneyTs.SetWithTooltipKeyAndArgs("Money", GameRun.Money);
	}

	public void OnDeckChanged()
	{
		string text = GameRun.BaseDeck.Count.ToString();
		deckSize.text = text;
		deckSizeGamepad.text = text;
	}

	public override void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		bool flag = PlatformPresentationSettings.isSwitchLayout || inputDevice == InputDeviceType.Gamepad;
		deckSizeGamepad.gameObject.SetActive(flag);
		deckSize.gameObject.SetActive(!flag);
	}

	public void ShowBaseDeck()
	{
		ShowCardsPayload payload = new ShowCardsPayload
		{
			Name = "Game.Deck".LocalizeFormat(),
			Description = "Cards.Show".LocalizeFormat(),
			Cards = GameRun.BaseDeck,
			InteractionType = InteractionType.None,
			CardZone = ShowCardZone.Library
		};
		UiManager.GetPanel<ShowCardsPanel>().Show(payload);
	}

	private void OnMenuClicked()
	{
		SettingPanel panel = UiManager.GetPanel<SettingPanel>();
		if (!panel.IsVisible)
		{
			panel.Show(SettingsPanelType.InGame);
		}
	}

	public void ToggleMapPanel()
	{
		MapPanel panel = UiManager.GetPanel<MapPanel>();
		if (panel.IsVisible)
		{
			panel.Hide();
		}
		else if (GameRun.CurrentStation != null)
		{
			panel.Show();
		}
	}

	public void SelectDeckButtonForGamepad()
	{
		EventSystem.current.SetSelectedGameObject(deckButton.gameObject);
	}

	private void SetCharacter(PlayerUnit playerUnit)
	{
		characterImage.sprite = ResourcesHelper.LoadCharacterAvatarSprite(playerUnit.ModelName);
		_characterTs.SetWithTooltipKeyAndArgs("Character", playerUnit.Name);
	}

	private void SetDifficulty()
	{
		difficultyImage.sprite = difficultyTable.GetValueOrDefault(GameRun.Difficulty);
		int puzzleLevel = PuzzleFlags.GetPuzzleLevel(GameRun.Puzzles);
		puzzleRankText.gameObject.SetActive(puzzleLevel > 0);
		puzzleRankText.text = puzzleLevel.ToString();
	}

	private void InitialVersionAndSeed()
	{
		gameVersion.text = VersionInfo.Current.Version;
		gameSeedButton.onClick.AddListener(CopySeed);
		SimpleTooltipSource.CreateWithTooltipKey(gameSeedButton.gameObject, "GameSeed").WithPosition(TooltipDirection.Bottom, TooltipAlignment.Max);
		copySeedHint.gameObject.SetActive(value: false);
		hintParent.SetActive(value: false);
	}

	private void SetSeed()
	{
		gameSeed.text = RandomGen.SeedToString(GameRun.RootSeed);
	}

	private void CopySeed()
	{
		GUIUtility.systemCopyBuffer = gameSeed.text;
		copySeedHint.gameObject.SetActive(value: true);
		_copySeedSequence.Kill();
		_copySeedSequence = DOTween.Sequence().Append(copySeedHint.DOFade(1f, 0.2f).From(0f)).AppendInterval(0.6f)
			.Append(copySeedHint.DOFade(0f, 0.2f))
			.OnComplete(() =>
			{
				copySeedHint.gameObject.SetActive(value: false);
			})
			.SetUpdate(isIndependentUpdate: true);
	}

	public void ShowGameSaveHint()
	{
		hintParent.SetActive(value: true);
		hintCircle.fillAmount = 0f;
		_saveHintSequence.Kill();
		_saveHintSequence = DOTween.Sequence().Join(hintTmp.DOFade(1f, 0.2f).From(0f)).Join(hintCircle.DOFade(1f, 0.2f).From(0f))
			.Append(hintCircle.DOFillAmount(1f, 3f).SetEase(Ease.Linear))
			.Append(hintTmp.DOFade(0f, 0.2f))
			.Join(hintCircle.DOFade(0f, 0.2f))
			.OnComplete(() =>
			{
				hintParent.SetActive(value: false);
			})
			.SetUpdate(isIndependentUpdate: true);
	}

	public void SetGameMode(GameSettingsSaveData saveData = null)
	{
		StringBuilder stringBuilder = new StringBuilder();
		int num = saveData?.TurboLevel ?? GameMaster.TurboLevel;
		if (num >= 2)
		{
			stringBuilder.Append("Setting.TurboPlaying".LocalizeFormat(num.ToString("G0")));
			stringBuilder.Append("  ");
		}
		switch (GameRun.Mode)
		{
		case GameMode.StoryMode:
			stringBuilder.Append("StartGame.StoryMode".Localize());
			break;
		case GameMode.FreeMode:
			stringBuilder.Append("StartGame.FreeMode".Localize());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		gameMode.text = stringBuilder.ToString();
	}

	public void SetDoremyLevel(bool show, int level)
	{
		if (level < 0)
		{
			level = 0;
			Debug.LogWarning("Doremy Level out of range.");
		}
		if (level > 10)
		{
			level = 10;
			Debug.LogWarning("Doremy Level out of range.");
		}
		doremyLevel.text = string.Format("System.DoremyLevel".Localize(), "UI.Numbers".LocalizeStrings()[level]);
		doremyLevel.gameObject.SetActive(show);
	}

	public void SetBattleStatus(BattleStatus status)
	{
		BattleStatus = status;
		RefreshBattleStatus();
	}

	private void RefreshBattleStatus()
	{
		switch (BattleStatus)
		{
		case BattleStatus.OutOfBattle:
			battleStatusText.gameObject.SetActive(value: false);
			break;
		case BattleStatus.BattleStart:
			battleStatusText.text = "Game.BattleStart".Localize();
			battleStatusText.gameObject.SetActive(value: true);
			break;
		case BattleStatus.PlayerTurn:
		{
			string text = string.Format("Game.RoundCounter".Localize(), Battle.RoundCounter);
			text += "  ";
			text = ((Battle.RoundCounter != Battle.Player.TurnCounter) ? (text + string.Format("Game.PlayerNameTurnCounter".Localize(), Battle.Player.ShortName, Battle.Player.TurnCounter)) : (text + string.Format("Game.PlayerNameTurn".Localize(), Battle.Player.ShortName)));
			battleStatusText.text = text;
			battleStatusText.gameObject.SetActive(value: true);
			break;
		}
		case BattleStatus.EnemyTurn:
		{
			string text = string.Format("Game.RoundCounter".Localize(), Battle.RoundCounter);
			text += "  ";
			text += "Game.EnemyTurn".Localize();
			battleStatusText.text = text;
			battleStatusText.gameObject.SetActive(value: true);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
