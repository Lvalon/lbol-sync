using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.SaveData;
using LBoL.Core.Units;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class MuseumPanel : UiPanel, IInputActionHandler
{
	private enum OrderStatus
	{
		Index,
		Rarity,
		Mana,
		Illustrator
	}

	private enum RevealStatus
	{
		All,
		Revealed,
		Unrevealed
	}

	private class CardsRows : RecyclableScrollRectWidget.IRecyclableScrollRectDataSource
	{
		private readonly int _rowSize;

		private readonly List<Card> _cards;

		public CardsRows(int rowSize, IEnumerable<Card> cards)
		{
			_rowSize = rowSize;
			_cards = cards.ToList();
		}

		public int GetItemCount()
		{
			if (_cards == null)
			{
				return 0;
			}
			return (_cards.Count + _rowSize - 1) / _rowSize;
		}

		public void SetCell(RecyclableScrollRectWidget.RecyclableCell cell, int index)
		{
			CardsRow cardsRow = (CardsRow)cell;
			int num = Math.Min(_cards.Count, (index + 1) * _rowSize);
			int num2 = Math.Min(num, index * _rowSize);
			cardsRow.SetCards(index, (num2 == num) ? Enumerable.Empty<Card>() : _cards.Skip(num2).Take(num));
		}
	}

	private enum AchievementStatus
	{
		All,
		Unlock,
		NotUnlock
	}

	private const int CardsPerRow = 5;

	[Header("General")]
	[SerializeField]
	private CommonToggleWidget cardsTab;

	[SerializeField]
	private CommonToggleWidget exhibitsTab;

	[SerializeField]
	private CommonToggleWidget achievementTab;

	[SerializeField]
	private Button returnButton;

	[Header("Card")]
	[SerializeField]
	private RectTransform cardsRoot;

	[SerializeField]
	private RecyclableScrollRectWidget cardsScrollRect;

	[SerializeField]
	private ScrollRect cardsFilterScrollRect;

	[SerializeField]
	private DropdownWidget orderDropdown;

	[SerializeField]
	private DropdownWidget revealDropdown;

	[SerializeField]
	private SwitchWidget orderSwitch;

	[SerializeField]
	private CommonToggleWidget cardUpgradedToggle;

	[SerializeField]
	private CommonToggleWidget cardStyleToggle;

	[SerializeField]
	private RectTransform characterToggleLayout;

	[SerializeField]
	private Toggle characterToggleTemplate;

	[SerializeField]
	private GameObject revealCountRoot;

	[SerializeField]
	private TextMeshProUGUI revealCountTmp;

	[SerializeField]
	private AssociationList<ManaColor, Toggle> manaFilterList;

	[SerializeField]
	private AssociationList<CardType, Toggle> typeFilterList;

	[SerializeField]
	private AssociationList<string, Sprite> portraitList;

	[SerializeField]
	private AssociationList<Rarity, Sprite> boothList;

	[SerializeField]
	private CommonButtonWidget clearTextFilter;

	[SerializeField]
	private TMP_InputField textFilter;

	[Header("Exhibit")]
	[SerializeField]
	private RectTransform exhibitsRoot;

	[SerializeField]
	private RectTransform exhibitsLayout;

	[SerializeField]
	private ScrollRect exhibitScrollRect;

	[SerializeField]
	private MuseumExhibitWidget exhibitWidgetTemplate;

	[SerializeField]
	private GameObject separatorLabelTemplate;

	[SerializeField]
	private GameObject infoPanelRoot;

	[SerializeField]
	private ExhibitWidget infoExhibit;

	[SerializeField]
	private TextMeshProUGUI infoExhibitName;

	[SerializeField]
	private TextMeshProUGUI infoExhibitRarity;

	[SerializeField]
	private Image infoExhibitBg;

	[SerializeField]
	private Image infoExhibitLockMask;

	[SerializeField]
	private MuseumExhibitTooltip museumExhibitTooltip;

	[SerializeField]
	private ScrollRect exhibitInfoScrollRect;

	[Header("Achievement")]
	[SerializeField]
	private RectTransform achievementRoot;

	[SerializeField]
	private RectTransform achievementParent;

	[SerializeField]
	private AchievementWidget achievementTemplate;

	[SerializeField]
	private TextMeshProUGUI achievementCountText;

	[SerializeField]
	private CommonToggleWidget allAchievementToggle;

	[SerializeField]
	private CommonToggleWidget unlockAchievementToggle;

	[SerializeField]
	private CommonToggleWidget notUnlockAchievementToggle;

	[SerializeField]
	private ScrollRect achievementScrollRect;

	[SerializeField]
	private RectTransform lifetimeGrid;

	[SerializeField]
	private RectTransform lifetimeTemplate;

	[SerializeField]
	private ScrollRect lifetimeScrollRect;

	[SerializeField]
	private VerticalLayoutGroup lifetimeLayoutGroup;

	[SerializeField]
	private VerticalLayoutGroup contentLayoutGroup;

	private RectTransform _lifetimeTotalBp;

	private RectTransform _lifetimeTime;

	private RectTransform _lifetimeGame;

	private RectTransform _lifetimeWin;

	private RectTransform _lifetimePerfect;

	private RectTransform _lifetimePuzzle;

	private LifetimeWidget _lifetimeTotalBpWidget;

	private LifetimeWidget _lifetimeTimeWidget;

	private LifetimeWidget _lifetimeGameWidget;

	private LifetimeWidget _lifetimeWinWidget;

	private LifetimeWidget _lifetimePerfectWidget;

	private LifetimeWidget _lifetimePuzzleWidget;

	private const float ExhibitWidgetSpaceX = 470f;

	private const float ExhibitWidgetSpaceY = 280f;

	private const int ExhibitWidgetRowMax = 5;

	private readonly Dictionary<string, Toggle> _characterFilterList = new Dictionary<string, Toggle>();

	private readonly Dictionary<int, List<MuseumExhibitWidget>> _exhibitWidgetDic = new Dictionary<int, List<MuseumExhibitWidget>>();

	private readonly Dictionary<int, GameObject> _exhibitLabelDic = new Dictionary<int, GameObject>();

	private List<Card> _lastCardData = new List<Card>();

	private int _lastUnrevealedCardCount;

	private const string NeutralCharacter = "Neutral";

	private const string DefaultCharacterFilter = "Reimu";

	private bool _initialized;

	private bool _exhibitsInitialized;

	private CanvasGroup _canvasGroup;

	private List<RectTransform> _lifetimeGird = new List<RectTransform>();

	private static bool _increaseOrder = true;

	private static OrderStatus _orderStatus;

	private static RevealStatus _revealStatus;

	private bool _oldDataInGrid;

	private bool _setupLifetimeGrid;

	private Tween _exhibitInfoAutoScrollTween;

	private Tween _exhibitInfoFirstDownTween;

	private Vector2 _scrollPosition;

	private string _currentProfileName;

	private const int AchievementPerRow = 6;

	public bool IsInitialized => _initialized;

	private static AchievementStatus CurrentAchievementStatus { get; set; }

	private static IEnumerable<PlayerUnit> GetSelectablePlayersForCurrentPlatform()
	{
		IEnumerable<PlayerUnit> selectablePlayers = Library.GetSelectablePlayers();
		if (!PlatformPresentationSettings.isSwitchLayout)
		{
			return selectablePlayers;
		}
		return selectablePlayers.Where((PlayerUnit p) => p.Id != "Alice");
	}

	public void Awake()
	{
		_characterFilterList.Add("Neutral", characterToggleTemplate);
		characterToggleTemplate.GetComponent<CharacterToggleWidget>().SetCharacter("Tooltip.EntityTitle.Neutral".Localize(), portraitList["Neutral"], isSelectable: true);
		foreach (PlayerUnit item in from player in GetSelectablePlayersForCurrentPlatform()
			orderby player.Config.Order
			select player)
		{
			PlayerUnitConfig config = item.Config;
			Toggle toggle = UnityEngine.Object.Instantiate(characterToggleTemplate, characterToggleLayout);
			_characterFilterList.Add(config.Id, toggle);
			toggle.GetComponent<CharacterToggleWidget>().SetCharacter(item.Name, portraitList[config.Id], config.IsSelectable);
		}
		characterToggleTemplate.transform.SetAsLastSibling();
		ApplyDefaultCharacterFilter();
		SimpleTooltipSource.CreateWithGeneralKey(cardStyleToggle.gameObject, "Museum.CardStyleFilter", "Museum.CardStyleTooltip");
		SimpleTooltipSource.CreateWithGeneralKey(revealCountRoot, "Museum.Revealed", "Museum.RevealDescription");
		_canvasGroup = GetComponent<CanvasGroup>();
		clearTextFilter.button.onClick.AddListener(() =>
		{
			ClearTextFilter();
		});
		textFilter.onValueChanged.AddListener(TextFilter);
		SteamDeckKeyboardHandler.Attach(textFilter, cardsTab.toggle.gameObject);
	}

	private void EnsureExhibitsInitialized()
	{
		if (_exhibitsInitialized)
		{
			return;
		}
		List<(Type, ExhibitConfig)> source = (from entry in Library.EnumerateExhibitTypes()
			orderby entry.config.Index
			select entry).ToList();
		bool flag = true;
		int i;
		for (i = 0; i < 9; i++)
		{
			List<(Type, ExhibitConfig)> list = source.Where(((Type exhibitType, ExhibitConfig config) entry) => entry.config.Index / 100 == i && !entry.config.IsDebug).ToList();
			if (list.Count < 1)
			{
				continue;
			}
			GameObject value = UnityEngine.Object.Instantiate(separatorLabelTemplate, exhibitsLayout);
			_exhibitLabelDic.Add(i, value);
			List<MuseumExhibitWidget> list2 = new List<MuseumExhibitWidget>();
			foreach (var item2 in list)
			{
				Type item = item2.Item1;
				MuseumExhibitWidget exhibitWidget = UnityEngine.Object.Instantiate(exhibitWidgetTemplate, exhibitsLayout);
				Exhibit exhibit = Library.CreateExhibit(item);
				exhibitWidget.Exhibit = exhibit;
				list2.Add(exhibitWidget);
				if (flag)
				{
					flag = false;
					exhibitWidget.exhibitWidget.gameObject.AddComponent<GamepadNavigationOrigin>();
				}
				exhibitWidget.exhibitWidget.ExhibitClicked += () =>
				{
					OnMuseumExhibitClick(exhibitWidget);
				};
			}
			_exhibitWidgetDic.Add(i, list2);
		}
		_exhibitsInitialized = true;
	}

	public bool Initialization()
	{
		if (Singleton<GameMaster>.Instance.CurrentProfile == null || _initialized)
		{
			return false;
		}
		IEnumerable<Type> enumerable = FilterCardByMana().Intersect(FilterCardByType()).Intersect(FilterCardByCharacter());
		List<Card> list = new List<Card>();
		int num = 0;
		foreach (Type item in enumerable)
		{
			Card card = Library.CreateCard(item);
			if ((GameMaster.ShowAllCardsInMuseum || card.Config.DebugLevel <= 1) && !card.Config.HideMesuem && (card.Config.DebugLevel != 1 || (bool)ResourcesHelper.TryGetCardImage(card.Id)))
			{
				if (IsCardLocked(card.Id) || !IsCardRevealed(card))
				{
					num++;
				}
				list.Add(card.CanUpgrade ? Library.CreateCard(item, cardUpgradedToggle.toggle.isOn) : card);
			}
		}
		list = SortCards(list);
		cardsScrollRect.scrollRect.onValueChanged.AddListener(OnCardScrollRectValueChanged);
		cardsScrollRect.ReloadData(new CardsRows(5, list));
		revealCountTmp.text = "Museum.Revealed".Localize() + $" {list.Count - num}/{list.Count}";
		_lastCardData = list;
		_lastUnrevealedCardCount = num;
		cardsTab.toggle.onValueChanged.AddListener(CardTabToggle);
		exhibitsTab.toggle.onValueChanged.AddListener(ExhibitTabToggle);
		achievementTab.toggle.onValueChanged.AddListener(AchievementTabToggle);
		SetDropdowns();
		orderDropdown.dropdown.onValueChanged.AddListener((int i) =>
		{
			CardOrder((OrderStatus)i);
		});
		revealDropdown.dropdown.onValueChanged.AddListener((int i) =>
		{
			CardOrder((RevealStatus)i);
		});
		orderSwitch.SetValueWithoutNotifier(_increaseOrder);
		orderSwitch.AddListener(CardOrder);
		cardUpgradedToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			RefreshCardsKeepPosition();
		});
		cardStyleToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			RefreshCards();
		});
		achievementScrollRect.onValueChanged.AddListener(OnAchievementScrollRectValueChanged);
		allAchievementToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			AchievementFilter(on, AchievementStatus.All);
		});
		unlockAchievementToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			AchievementFilter(on, AchievementStatus.Unlock);
		});
		notUnlockAchievementToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			AchievementFilter(on, AchievementStatus.NotUnlock);
		});
		_initialized = true;
		return true;
	}

	private void SetupLifetimeGrid()
	{
		bool flag = Singleton<GameMaster>.Instance.CurrentProfile.BluePoint != 0;
		if (_setupLifetimeGrid && _oldDataInGrid == flag)
		{
			return;
		}
		if (_lifetimeGird != null)
		{
			foreach (RectTransform item in _lifetimeGird)
			{
				UnityEngine.Object.Destroy(item.gameObject);
			}
		}
		_lifetimeGird = new List<RectTransform>();
		_lifetimeTotalBp = UnityEngine.Object.Instantiate(lifetimeTemplate, lifetimeGrid);
		_lifetimeTotalBpWidget = _lifetimeTotalBp.GetComponent<LifetimeWidget>();
		_lifetimeTotalBpWidget.Initialize("TotalBp", noDataHint: false, flag);
		_lifetimeTotalBp.gameObject.SetActive(value: true);
		_lifetimeGird.Add(_lifetimeTotalBp);
		_lifetimeTime = UnityEngine.Object.Instantiate(lifetimeTemplate, lifetimeGrid);
		_lifetimeTimeWidget = _lifetimeTime.GetComponent<LifetimeWidget>();
		_lifetimeTimeWidget.Initialize("Time");
		_lifetimeTime.gameObject.SetActive(value: true);
		_lifetimeGird.Add(_lifetimeTime);
		_lifetimeGame = UnityEngine.Object.Instantiate(lifetimeTemplate, lifetimeGrid);
		_lifetimeGameWidget = _lifetimeGame.GetComponent<LifetimeWidget>();
		_lifetimeGameWidget.Initialize("Game");
		_lifetimeGame.gameObject.SetActive(value: true);
		_lifetimeGird.Add(_lifetimeGame);
		_lifetimeWin = UnityEngine.Object.Instantiate(lifetimeTemplate, lifetimeGrid);
		_lifetimeWinWidget = _lifetimeWin.GetComponent<LifetimeWidget>();
		_lifetimeWinWidget.Initialize("Win");
		_lifetimeWin.gameObject.SetActive(value: true);
		_lifetimeGird.Add(_lifetimeWin);
		_lifetimePerfect = UnityEngine.Object.Instantiate(lifetimeTemplate, lifetimeGrid);
		_lifetimePerfectWidget = _lifetimePerfect.GetComponent<LifetimeWidget>();
		_lifetimePerfectWidget.Initialize("Perfect");
		_lifetimePerfect.gameObject.SetActive(value: true);
		_lifetimeGird.Add(_lifetimePerfect);
		_lifetimePuzzle = UnityEngine.Object.Instantiate(lifetimeTemplate, lifetimeGrid);
		_lifetimePuzzleWidget = _lifetimePuzzle.GetComponent<LifetimeWidget>();
		_lifetimePuzzleWidget.Initialize("Puzzle", flag);
		_lifetimePuzzle.gameObject.SetActive(value: true);
		_lifetimeGird.Add(_lifetimePuzzle);
		lifetimeTemplate.gameObject.SetActive(value: false);
		_oldDataInGrid = flag;
		_setupLifetimeGrid = true;
	}

	public void UpdateLifetimeGrid()
	{
		float num = 0f;
		foreach (RectTransform item in _lifetimeGird)
		{
			if (!(item == null) && !(item.gameObject == null))
			{
				num += item.sizeDelta.y;
			}
		}
		lifetimeGrid.sizeDelta = new Vector2(lifetimeGrid.sizeDelta.x, num);
		if (lifetimeLayoutGroup != null)
		{
			lifetimeLayoutGroup.CalculateLayoutInputVertical();
			lifetimeLayoutGroup.SetLayoutVertical();
		}
		if (contentLayoutGroup != null)
		{
			contentLayoutGroup.CalculateLayoutInputVertical();
			contentLayoutGroup.SetLayoutVertical();
			contentLayoutGroup.GetComponent<ContentSizeFitter>().SetLayoutVertical();
		}
		lifetimeScrollRect.normalizedPosition = Vector2.one;
	}

	public override void OnLocaleChanged()
	{
		base.OnLocaleChanged();
		foreach (var (num2, _) in _exhibitLabelDic)
		{
			_exhibitLabelDic[num2].GetComponentInChildren<TextMeshProUGUI>().text = $"Museum.ExhibitType.T{num2}".Localize();
		}
		foreach (KeyValuePair<string, Toggle> characterFilter in _characterFilterList)
		{
			if (characterFilter.Key == "Neutral")
			{
				characterFilter.Value.GetComponent<CharacterToggleWidget>().SetCharacter("Tooltip.EntityTitle.Neutral".Localize(), portraitList["Neutral"], isSelectable: true);
				continue;
			}
			PlayerUnit playerUnit = Library.CreatePlayerUnit(characterFilter.Key);
			characterFilter.Value.GetComponent<CharacterToggleWidget>().SetCharacter(playerUnit.Name, portraitList[characterFilter.Key], playerUnit.Config.IsSelectable);
		}
		SetDropdowns();
	}

	public override void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		base.OnInputDeviceChanged(inputDevice);
		OnCardScrollRectValueChanged(cardsScrollRect.scrollRect.normalizedPosition);
		OnAchievementScrollRectValueChanged(achievementScrollRect.normalizedPosition);
		if (inputDevice == InputDeviceType.Gamepad)
		{
			TryStartExhibitInfoAutoScroll();
		}
		else
		{
			StopExhibitInfoAutoScroll();
		}
	}

	private bool ShouldAutoScrollExhibitInfo()
	{
		return Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad;
	}

	private void TryStartExhibitInfoAutoScroll()
	{
		if (infoPanelRoot.activeSelf && ShouldAutoScrollExhibitInfo())
		{
			StartExhibitInfoAutoScroll();
		}
	}

	private void StartExhibitInfoAutoScroll()
	{
		StopExhibitInfoAutoScroll();
		ScrollRect sr = exhibitInfoScrollRect;
		RectTransform content = sr.content;
		RectTransform viewport = sr.viewport;
		if (content == null || viewport == null)
		{
			return;
		}
		float height = content.rect.height;
		float height2 = viewport.rect.height;
		if (!(height <= height2))
		{
			float num = (height - height2) / 100f;
			float num2 = num * sr.verticalNormalizedPosition;
			_exhibitInfoFirstDownTween = DOTween.To(() => sr.verticalNormalizedPosition, (float v) =>
			{
				sr.verticalNormalizedPosition = v;
			}, 0f, num2).SetEase(Ease.InOutSine);
			_exhibitInfoAutoScrollTween = DOTween.Sequence().AppendInterval(num2 + 1f).Append(DOTween.To(() => sr.verticalNormalizedPosition, (float v) =>
			{
				sr.verticalNormalizedPosition = v;
			}, 1f, num).SetEase(Ease.InOutSine))
				.AppendInterval(1f)
				.Append(DOTween.To(() => sr.verticalNormalizedPosition, (float v) =>
				{
					sr.verticalNormalizedPosition = v;
				}, 0f, num).SetEase(Ease.InOutSine))
				.AppendInterval(1f)
				.SetLoops(-1)
				.SetUpdate(isIndependentUpdate: true);
		}
	}

	private void StopExhibitInfoAutoScroll()
	{
		_exhibitInfoAutoScrollTween?.Kill();
		_exhibitInfoAutoScrollTween = null;
		_exhibitInfoFirstDownTween?.Kill();
		_exhibitInfoFirstDownTween = null;
	}

	private void OnCardScrollRectValueChanged(Vector2 vec)
	{
		bool interactable = true;
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			interactable = vec.y > 0.999f;
		}
		orderDropdown.GetComponentInChildren<Selectable>().interactable = interactable;
		revealDropdown.GetComponentInChildren<Selectable>().interactable = interactable;
		orderSwitch.GetComponent<Selectable>().interactable = interactable;
		cardUpgradedToggle.GetComponent<Selectable>().interactable = interactable;
		cardStyleToggle.GetComponent<Selectable>().interactable = interactable;
	}

	private void OnAchievementScrollRectValueChanged(Vector2 vec)
	{
		bool interactable = true;
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			interactable = vec.y > 0.98f;
		}
		allAchievementToggle.GetComponent<Selectable>().interactable = interactable;
		unlockAchievementToggle.GetComponent<Selectable>().interactable = interactable;
		notUnlockAchievementToggle.GetComponent<Selectable>().interactable = interactable;
	}

	public void OnGamepadPairButtonActive(float valueStep)
	{
		ToggleGroup componentInChildren = GetComponentInChildren<ToggleGroup>();
		int num = (int)((float)GetTabIndex() + valueStep);
		if (num >= 0 && num < componentInChildren.transform.childCount)
		{
			Toggle component = componentInChildren.transform.GetChild(num).GetComponent<Toggle>();
			if (component != null)
			{
				component.isOn = true;
			}
		}
	}

	private void SetExhibitNavigation(MuseumExhibitWidget museumExhibit, int key, int index)
	{
		Button component = museumExhibit.exhibitWidget.GetComponent<Button>();
		Navigation navigation = new Navigation
		{
			mode = Navigation.Mode.Explicit
		};
		if (index % 9 != 0 && (index - 5) % 9 != 0)
		{
			navigation.selectOnLeft = _exhibitWidgetDic[key][index - 1].exhibitWidget.GetComponent<Button>();
		}
		if ((index + 1) % 9 != 0 && (index - 4) % 9 != 0 && index + 1 < _exhibitWidgetDic[key].Count)
		{
			navigation.selectOnRight = _exhibitWidgetDic[key][index + 1].exhibitWidget.GetComponent<Button>();
		}
		int num = index % 9;
		int num2 = 0;
		bool flag = true;
		if (num > 4)
		{
			num2 = index - num + 8;
			flag = false;
		}
		else
		{
			num2 = index - num + 4;
		}
		if (num2 + 1 >= _exhibitWidgetDic[key].Count)
		{
			if (key + 1 <= _exhibitWidgetDic.Count)
			{
				if (flag)
				{
					int num3 = num;
					if (num3 >= _exhibitWidgetDic[key + 1].Count)
					{
						num3 = _exhibitWidgetDic[key + 1].Count - 1;
					}
					navigation.selectOnDown = _exhibitWidgetDic[key + 1][num3].exhibitWidget.GetComponent<Button>();
				}
				else
				{
					int num4 = num - 5;
					if (num4 >= _exhibitWidgetDic[key + 1].Count)
					{
						num4 = _exhibitWidgetDic[key + 1].Count - 1;
					}
					navigation.selectOnDown = _exhibitWidgetDic[key + 1][num4].exhibitWidget.GetComponent<Button>();
				}
			}
		}
		else if (flag)
		{
			int num5 = num + 5;
			if (num5 >= 9)
			{
				num5 = 8;
			}
			int num6 = index - num + num5;
			if (num6 >= _exhibitWidgetDic[key].Count)
			{
				num6 = _exhibitWidgetDic[key].Count - 1;
			}
			navigation.selectOnDown = _exhibitWidgetDic[key][num6].exhibitWidget.GetComponent<Button>();
		}
		else
		{
			int num7 = num + 4;
			int num8 = index - num + num7;
			if (num8 >= _exhibitWidgetDic[key].Count)
			{
				num8 = _exhibitWidgetDic[key].Count - 1;
			}
			navigation.selectOnDown = _exhibitWidgetDic[key][num8].exhibitWidget.GetComponent<Button>();
		}
		if (index < 5)
		{
			if (key > 1)
			{
				int count = _exhibitWidgetDic[key - 1].Count;
				if (count % 9 > 0 && count % 9 <= 5)
				{
					int num9 = count - count % 9 + index;
					if (num9 >= count)
					{
						num9 = count - 1;
					}
					navigation.selectOnUp = _exhibitWidgetDic[key - 1][num9].exhibitWidget.GetComponent<Button>();
				}
				else
				{
					int num10 = count - count % 9 + 5 + index;
					if (count % 9 == 0)
					{
						num10 -= 9;
					}
					if (num10 >= count)
					{
						num10 = count - 1;
					}
					navigation.selectOnUp = _exhibitWidgetDic[key - 1][num10].exhibitWidget.GetComponent<Button>();
				}
			}
		}
		else if (flag)
		{
			int num11 = num - 4;
			if (num11 >= 0)
			{
				num11 = -1;
			}
			int index2 = index - num + num11;
			navigation.selectOnUp = _exhibitWidgetDic[key][index2].exhibitWidget.GetComponent<Button>();
		}
		else
		{
			int num12 = num - 5;
			int index3 = index - num + num12;
			navigation.selectOnUp = _exhibitWidgetDic[key][index3].exhibitWidget.GetComponent<Button>();
		}
		component.navigation = navigation;
	}

	private void SetDropdowns()
	{
		orderDropdown.dropdown.ClearOptions();
		orderDropdown.dropdown.AddOptions(new List<string>
		{
			"Game.IndexOrder".Localize(),
			"Game.RarityOrder".Localize(),
			"Game.ManaAmountOrder".Localize(),
			"Game.IllustratorOrder".Localize()
		});
		orderDropdown.dropdown.SetValueWithoutNotify((int)_orderStatus);
		revealDropdown.dropdown.ClearOptions();
		revealDropdown.dropdown.AddOptions(new List<string>
		{
			"Museum.AllCards".Localize(),
			"Museum.Revealed".Localize(),
			"Museum.UnRevealed".Localize()
		});
		revealDropdown.dropdown.SetValueWithoutNotify((int)_revealStatus);
	}

	private void SetExhibitWidgetPositionAnim()
	{
		int num = 9;
		float num2 = -100f;
		float num3 = 0f;
		foreach (var (num5, list2) in _exhibitWidgetDic)
		{
			_ = list2.Count / num;
			_exhibitLabelDic[num5].GetComponentInChildren<TextMeshProUGUI>().text = $"Museum.ExhibitType.T{num5}".Localize();
			RectTransform component = _exhibitLabelDic[num5].GetComponent<RectTransform>();
			float y = component.sizeDelta.y;
			component.sizeDelta = new Vector2(0f, y);
			component.anchoredPosition = new Vector2(0f, num2);
			num2 -= 100f;
			for (int i = 0; i < list2.Count; i++)
			{
				int num6 = i / num;
				int num7 = i % num;
				float num8 = ((num7 / 5 >= 1) ? (470f * (0.5f + (float)(num7 % 5))) : (470f * (float)num7));
				num8 += 100f;
				float num9 = ((num7 / 5 >= 1) ? 280f : 0f);
				num3 = (float)(-2 * num6) * 280f - num9 + num2;
				list2[i].GetComponent<CanvasGroup>().alpha = 1f;
				list2[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(num8, num3);
				SetExhibitNavigation(list2[i], num5, i);
			}
			num2 = num3 - 800f;
		}
		RefreshExhibits();
		exhibitsLayout.sizeDelta = new Vector2(exhibitsLayout.sizeDelta.x, 0f - num2 + 100f);
	}

	private void RefreshExhibits()
	{
		foreach (var (_, list2) in _exhibitWidgetDic)
		{
			for (int i = 0; i < list2.Count; i++)
			{
				string id = list2[i].Exhibit.Id;
				list2[i].IsLock = IsExhibitLocked(id);
				list2[i].IsReveal = IsExhibitRevealed(id);
				list2[i].Refresh();
			}
		}
	}

	public void OnMuseumExhibitClick(MuseumExhibitWidget exhibit)
	{
		if (!exhibit.IsLock)
		{
			infoExhibitLockMask.gameObject.SetActive(exhibit.IsLock);
			infoExhibit.MainImage.color = ((exhibit.IsLock || !exhibit.IsReveal) ? Color.black : Color.white);
			museumExhibitTooltip.gameObject.SetActive(!exhibit.IsLock && exhibit.IsReveal);
			if (exhibit.IsLock)
			{
				infoExhibitName.text = "Museum.LockExhibit".Localize();
			}
			else if (!exhibit.IsReveal)
			{
				infoExhibitName.text = "Museum.UnRevealExhibit".Localize();
			}
			else
			{
				infoExhibitName.text = exhibit.Exhibit.Name;
				museumExhibitTooltip.SetExhibit(exhibit.Exhibit);
			}
			infoExhibit.Exhibit = exhibit.Exhibit;
			infoExhibitRarity.text = ("Rarity." + exhibit.Exhibit.Config.Rarity).Localize();
			infoExhibitBg.sprite = boothList[exhibit.Exhibit.Config.Rarity] ?? boothList[Rarity.Common];
			infoPanelRoot.SetActive(value: true);
			TryStartExhibitInfoAutoScroll();
		}
	}

	public void ResetCardTab()
	{
		foreach (KeyValuePair<ManaColor, Toggle> manaFilter in manaFilterList)
		{
			manaFilter.Value.SetIsOnWithoutNotify(value: false);
		}
		ApplyDefaultCharacterFilter();
		foreach (KeyValuePair<CardType, Toggle> typeFilter in typeFilterList)
		{
			typeFilter.Value.SetIsOnWithoutNotify(value: true);
		}
		_increaseOrder = true;
		orderSwitch.SetValueWithoutNotifier(value: true);
		_orderStatus = OrderStatus.Index;
		_revealStatus = RevealStatus.All;
		orderDropdown.dropdown.SetValueWithoutNotify(0);
		revealDropdown.dropdown.SetValueWithoutNotify(0);
		cardUpgradedToggle.toggle.SetIsOnWithoutNotify(value: false);
		cardStyleToggle.toggle.SetIsOnWithoutNotify(value: false);
		cardsScrollRect.scrollRect.normalizedPosition = Vector2.one;
		cardsScrollRect.OnValueChangedListener(Vector2.one);
		cardsFilterScrollRect.normalizedPosition = Vector2.one;
		ClearTextFilter(refresh: false);
		RefreshCards();
	}

	private void ApplyDefaultCharacterFilter()
	{
		foreach (KeyValuePair<string, Toggle> characterFilter in _characterFilterList)
		{
			characterFilter.Value.SetIsOnWithoutNotify(value: true);
		}
		if (PlatformPresentationSettings.isActualSwitchRuntime && _characterFilterList.TryGetValue("Reimu", out var value))
		{
			value.SetIsOnWithoutNotify(value: false);
		}
	}

	public void ResetExhibitTab()
	{
		StopExhibitInfoAutoScroll();
		infoPanelRoot.SetActive(value: false);
		infoExhibitBg.sprite = boothList[Rarity.Common];
		exhibitScrollRect.normalizedPosition = Vector2.one;
	}

	public void RefreshCards()
	{
		InternalRefreshCards(keepPosition: false);
	}

	public void RefreshCardsKeepPosition()
	{
		InternalRefreshCards(keepPosition: true);
	}

	private void InternalRefreshCards(bool keepPosition)
	{
		if (keepPosition)
		{
			_scrollPosition = cardsScrollRect.scrollRect.normalizedPosition;
		}
		IEnumerable<Type> enumerable = FilterCardByMana().Intersect(FilterCardByType()).Intersect(FilterCardByCharacter());
		List<Card> list = new List<Card>();
		int num = 0;
		foreach (Type item in enumerable)
		{
			Card card = Library.CreateCard(item);
			if ((!GameMaster.ShowAllCardsInMuseum && card.Config.DebugLevel > 1) || card.Config.HideMesuem || (card.Config.DebugLevel == 1 && !ResourcesHelper.TryGetCardImage(card.Id)) || (cardStyleToggle.toggle.isOn && card.Config.SubIllustrator.Count == 0))
			{
				continue;
			}
			switch (_revealStatus)
			{
			case RevealStatus.Revealed:
				if (!IsCardRevealed(card))
				{
					continue;
				}
				break;
			case RevealStatus.Unrevealed:
				if (IsCardRevealed(card))
				{
					continue;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case RevealStatus.All:
				break;
			}
			if (card.CanUpgrade && cardUpgradedToggle.toggle.isOn)
			{
				card.Upgrade();
			}
			string text = textFilter.text.ToLower();
			if (text.IsNullOrEmpty() || Filter(card, text))
			{
				if (IsCardLocked(card.Id) || !IsCardRevealed(card))
				{
					num++;
				}
				list.Add(card);
			}
		}
		list = SortCards(list);
		bool flag = false;
		if (num != _lastUnrevealedCardCount && _lastUnrevealedCardCount != -1)
		{
			flag = true;
		}
		else if (_lastCardData.Count == list.Count)
		{
			for (int i = 0; i < _lastCardData.Count; i++)
			{
				if (_lastCardData[i].Id != list[i].Id || _lastCardData[i].IsUpgraded != list[i].IsUpgraded)
				{
					flag = true;
				}
			}
		}
		else
		{
			flag = true;
		}
		if (flag)
		{
			cardsScrollRect.ReloadData(new CardsRows(5, list));
		}
		revealCountTmp.text = "Museum.Revealed".Localize() + $" {list.Count - num}/{list.Count}";
		_lastCardData = list;
		cardsScrollRect.scrollRect.normalizedPosition = (keepPosition ? _scrollPosition : Vector2.one);
		cardsScrollRect.OnValueChangedListener(keepPosition ? _scrollPosition : Vector2.one);
	}

	private static List<Card> SortCards(IEnumerable<Card> cards)
	{
		return _orderStatus switch
		{
			OrderStatus.Index => _increaseOrder ? cards.OrderBy((Card card) => card.Config.Index).ToList() : cards.OrderByDescending((Card card) => card.Config.Index).ToList(), 
			OrderStatus.Rarity => _increaseOrder ? (from card in cards
				orderby card.Config.Rarity, card.Config.Index
				select card).ToList() : (from card in cards
				orderby card.Config.Rarity descending, card.Config.Index descending
				select card).ToList(), 
			OrderStatus.Mana => _increaseOrder ? (from card in cards
				orderby card.IsForbidden, card.Config.IsXCost, card.Cost.Amount, card.Config.Index
				select card).ToList() : (from card in cards
				orderby card.IsForbidden descending, card.Config.IsXCost descending, card.Cost.Amount descending, card.Config.Index descending
				select card).ToList(), 
			OrderStatus.Illustrator => _increaseOrder ? (from card in cards
				orderby GameMaster.GetPreferredCardIllustrator(card) ?? card.Config.Illustrator, card.Config.Index
				select card).ToList() : (from card in cards
				orderby GameMaster.GetPreferredCardIllustrator(card) ?? card.Config.Illustrator descending, card.Config.Index descending
				select card).ToList(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private void CardOrder(bool increase)
	{
		_increaseOrder = increase;
		RefreshCards();
	}

	private void CardOrder(OrderStatus status)
	{
		_orderStatus = status;
		RefreshCards();
	}

	private void CardOrder(RevealStatus status)
	{
		_revealStatus = status;
		RefreshCards();
	}

	private IEnumerable<Type> FilterCardByCharacter()
	{
		List<Type> list = new List<Type>();
		string[] array = (from kv in _characterFilterList
			where !kv.Value.isOn
			select kv.Key).ToArray();
		foreach (var (item, cardConfig) in Library.EnumerateCardTypes())
		{
			if (array.Length == 0)
			{
				list.Add(item);
			}
			if (Enumerable.Contains(array, cardConfig.Owner))
			{
				list.Add(item);
			}
			if (Enumerable.Contains(array, "Neutral") && string.IsNullOrWhiteSpace(cardConfig.Owner))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<Type> FilterCardByMana()
	{
		List<Type> list = new List<Type>();
		ManaColor[] array = (from kv in manaFilterList
			where kv.Value.isOn
			select kv.Key).ToArray();
		foreach (var (item, cardConfig) in Library.EnumerateCardTypes())
		{
			if (array.Length == 0)
			{
				list.Add(item);
			}
			if (Enumerable.Contains(array, ManaColor.Philosophy))
			{
				if (cardConfig.Colors.Count > 1 && cardConfig.Colors.Intersect(array).ToArray().Length >= array.Length - 1)
				{
					list.Add(item);
				}
				continue;
			}
			if (Enumerable.Contains(array, ManaColor.Colorless) && (cardConfig.Colors.Count <= 0 || cardConfig.Colors.Contains(ManaColor.Colorless)))
			{
				list.Add(item);
			}
			if (cardConfig.Colors.Intersect(array).ToArray().Length >= 1)
			{
				list.Add(item);
			}
		}
		return list;
	}

	private IEnumerable<Type> FilterCardByType()
	{
		List<Type> list = new List<Type>();
		CardType[] array = (from kv in typeFilterList
			where !kv.Value.isOn
			select kv.Key).ToArray();
		foreach (var (item, cardConfig) in Library.EnumerateCardTypes())
		{
			if (array.Length == 0)
			{
				list.Add(item);
			}
			else if (Enumerable.Contains(array, cardConfig.Type))
			{
				list.Add(item);
			}
		}
		return list;
	}

	private static void HideTabRoot(GameObject root)
	{
		if (root.activeSelf)
		{
			root.GetComponent<CanvasGroup>().DOFade(0f, 0.2f).OnComplete(() =>
			{
				root.gameObject.SetActive(value: false);
			});
		}
	}

	private static void ShowTabRoot(GameObject root)
	{
		root.SetActive(value: true);
		root.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f);
	}

	protected override void OnShowing()
	{
		cardsTab.toggle.SetIsOnWithoutNotify(value: true);
		ResetToCardTab();
		cardsScrollRect.ShowWithDelay();
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Museum);
		_canvasGroup.interactable = false;
		UiManager.PushActionHandler(this);
	}

	public void EnableInteraction()
	{
		_canvasGroup.interactable = true;
	}

	protected override void OnHiding()
	{
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Idle);
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		if (EventSystem.current.currentSelectedGameObject == textFilter.gameObject)
		{
			GamepadNavigationManager.RefreshSelection();
		}
		else if (DropdownWidget.CurrentActiveDropdown != null)
		{
			DropdownWidget.CurrentActiveDropdown.dropdown.Hide();
		}
		else
		{
			returnButton.onClick.Invoke();
		}
	}

	private void ResetToCardTab()
	{
		ShowTabRoot(cardsRoot.gameObject);
		HideTabRoot(exhibitsRoot.gameObject);
		HideTabRoot(achievementRoot.gameObject);
		ResetCardTab();
	}

	private void CardTabToggle(bool on)
	{
		if (on && !cardsRoot.gameObject.activeSelf)
		{
			ShowTabRoot(cardsRoot.gameObject);
			HideTabRoot(exhibitsRoot.gameObject);
			HideTabRoot(achievementRoot.gameObject);
			ResetCardTab();
			GamepadNavigationManager.RefreshSelection();
		}
	}

	private void ExhibitTabToggle(bool on)
	{
		if (on && !exhibitsRoot.gameObject.activeSelf)
		{
			ShowTabRoot(exhibitsRoot.gameObject);
			HideTabRoot(cardsRoot.gameObject);
			HideTabRoot(achievementRoot.gameObject);
			EnsureExhibitsInitialized();
			SetExhibitWidgetPositionAnim();
			ResetExhibitTab();
			RefreshExhibits();
			GamepadNavigationManager.RefreshSelection();
		}
	}

	private void AchievementTabToggle(bool on)
	{
		if (on && !achievementRoot.gameObject.activeSelf)
		{
			ShowTabRoot(achievementRoot.gameObject);
			HideTabRoot(cardsRoot.gameObject);
			HideTabRoot(exhibitsRoot.gameObject);
			ResetAchievement();
			if (!_setupLifetimeGrid || _currentProfileName != Singleton<GameMaster>.Instance.CurrentProfile.Name)
			{
				_currentProfileName = Singleton<GameMaster>.Instance.CurrentProfile.Name;
				SetupLifetimeGrid();
				RefreshLifetimeData();
				UpdateLifetimeGrid();
			}
			GamepadNavigationManager.RefreshSelection();
		}
	}

	public static bool IsCardLocked(string cardId)
	{
		return ExpHelper.GetCardUnlockLevel(cardId) > Singleton<GameMaster>.Instance.CurrentProfileLevel;
	}

	public static bool IsCardRevealed(Card card)
	{
		if (card.Config.Revealable && card.Config.DebugLevel <= 0)
		{
			return Singleton<GameMaster>.Instance.CurrentProfile.CardsRevealed.Contains(card.Id);
		}
		return true;
	}

	public static bool IsExhibitLocked(string exhibitId)
	{
		return ExpHelper.GetExhibitUnlockLevel(exhibitId) > Singleton<GameMaster>.Instance.CurrentProfileLevel;
	}

	public static bool IsExhibitRevealed(string exhibitId)
	{
		if (ExhibitConfig.FromId(exhibitId).Revealable)
		{
			return Singleton<GameMaster>.Instance.CurrentProfile.ExhibitsRevealed.Contains(exhibitId);
		}
		return true;
	}

	public int GetTabIndex()
	{
		return GetComponentInChildren<ToggleGroup>().GetFirstActiveToggle().transform.GetSiblingIndex();
	}

	private void ClearTextFilter(bool refresh = true)
	{
		textFilter.SetTextWithoutNotify("");
		clearTextFilter.gameObject.SetActive(value: false);
		if (refresh)
		{
			RefreshCards();
		}
	}

	private void TextFilter(string text)
	{
		clearTextFilter.gameObject.SetActive(!text.IsNullOrEmpty());
		RefreshCards();
	}

	private static bool Filter(Card card, string filter)
	{
		if (("CardType." + card.CardType).Localize().IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) < 0 && card.Name.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) < 0)
		{
			return card.Description.IndexOf(filter, StringComparison.CurrentCultureIgnoreCase) >= 0;
		}
		return true;
	}

	private void ResetAchievement()
	{
		allAchievementToggle.toggle.SetIsOnWithoutNotify(value: true);
		unlockAchievementToggle.toggle.SetIsOnWithoutNotify(value: false);
		notUnlockAchievementToggle.toggle.SetIsOnWithoutNotify(value: false);
		CurrentAchievementStatus = AchievementStatus.All;
		RefreshAchievement();
		achievementScrollRect.normalizedPosition = Vector2.one;
	}

	private void RefreshAchievement()
	{
		achievementParent.DestroyChildren();
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		int num = 0;
		int num2 = 0;
		foreach (AchievementConfig item in AchievementConfig.AllConfig())
		{
			bool flag = currentProfile.Achievements.Contains(item.Id);
			if (flag)
			{
				num++;
			}
			num2++;
			switch (CurrentAchievementStatus)
			{
			case AchievementStatus.Unlock:
				if (!flag)
				{
					continue;
				}
				break;
			case AchievementStatus.NotUnlock:
				if (flag)
				{
					continue;
				}
				break;
			default:
				throw new ArgumentOutOfRangeException();
			case AchievementStatus.All:
				break;
			}
			AchievementWidget achievementWidget = UnityEngine.Object.Instantiate(achievementTemplate, achievementParent);
			if (item.Id == "SeijaSpecial" && currentProfile.Achievements.Contains("Seija"))
			{
				achievementWidget.SetAchievement(item, currentProfile.Achievements.Contains(item.Id), reveal: true);
			}
			else
			{
				achievementWidget.SetAchievement(item, currentProfile.Achievements.Contains(item.Id));
			}
		}
		achievementCountText.text = "Museum.AchievementCount".Localize() + $" {num}/{num2}";
	}

	private void AchievementFilter(bool on, AchievementStatus status)
	{
		if (on)
		{
			CurrentAchievementStatus = status;
			RefreshAchievement();
		}
	}

	private static string SecondToHour(int seconds)
	{
		int num = Math.DivRem(Math.DivRem(seconds, 60, out var result), 60, out var result2);
		return $"{num}:{result2:00}:{result:00}";
	}

	private void RefreshLifetimeData()
	{
		ProfileSaveData currentProfile = Singleton<GameMaster>.Instance.CurrentProfile;
		CharacterStatsSaveData[] characterStats = currentProfile.CharacterStats;
		_lifetimeTotalBpWidget.SetTotalValue(currentProfile.TotalBluePoint);
		_lifetimeTotalBpWidget.UpdateCharacterStatus(characterStats.ToDictionary((CharacterStatsSaveData characterStat) => characterStat.CharacterId, (CharacterStatsSaveData characterStat) => characterStat.TotalBluePoint.ToString()));
		_lifetimeTimeWidget.SetTotalValue(SecondToHour(currentProfile.TotalPlaySeconds));
		_lifetimeTimeWidget.UpdateCharacterStatus(characterStats.ToDictionary((CharacterStatsSaveData characterStat) => characterStat.CharacterId, (CharacterStatsSaveData characterStat) => SecondToHour(characterStat.TotalPlaySeconds)));
		_lifetimeGameWidget.SetTotalValue(currentProfile.FailCount + currentProfile.SuccessCount + currentProfile.PerfectSuccessCount);
		_lifetimeGameWidget.UpdateCharacterStatus(characterStats.ToDictionary((CharacterStatsSaveData characterStat) => characterStat.CharacterId, (CharacterStatsSaveData characterStat) => (characterStat.FailCount + characterStat.SuccessCount + characterStat.PerfectSuccessCount).ToString()));
		_lifetimeWinWidget.SetTotalValue(currentProfile.SuccessCount + currentProfile.PerfectSuccessCount);
		_lifetimeWinWidget.UpdateCharacterStatus(characterStats.ToDictionary((CharacterStatsSaveData characterStat) => characterStat.CharacterId, (CharacterStatsSaveData characterStat) => (characterStat.SuccessCount + characterStat.PerfectSuccessCount).ToString()));
		_lifetimePerfectWidget.SetTotalValue(currentProfile.PerfectSuccessCount);
		_lifetimePerfectWidget.UpdateCharacterStatus(characterStats.ToDictionary((CharacterStatsSaveData characterStat) => characterStat.CharacterId, (CharacterStatsSaveData characterStat) => characterStat.PerfectSuccessCount.ToString()));
		_lifetimePuzzleWidget.SetTotalValue(currentProfile.TotalPuzzleCount);
		_lifetimePuzzleWidget.UpdateCharacterStatus(characterStats.ToDictionary((CharacterStatsSaveData characterStat) => characterStat.CharacterId, (CharacterStatsSaveData characterStat) => characterStat.PuzzleCount.ToString()));
	}
}
