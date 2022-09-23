using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class MuseumPanel : UiPanel, IInputActionHandler
{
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

	private const int CardsPerRow = 5;

	[Header("分页栏引用")]
	[SerializeField]
	private Toggle cardsPanelToggle;

	[SerializeField]
	private Toggle exhibitsPanelToggle;

	[SerializeField]
	private Button returnButton;

	[Header("卡牌面板引用")]
	[SerializeField]
	private RectTransform cardsRoot;

	[SerializeField]
	private RecyclableScrollRectWidget cardsScrollRect;

	[SerializeField]
	private ScrollRect cardsFilterScrollRect;

	[SerializeField]
	private Toggle cardUpgradedFilter;

	[SerializeField]
	private Toggle cardStyleFilter;

	[SerializeField]
	private RectTransform characterToggleLayout;

	[SerializeField]
	private Toggle characterToggleTemplate;

	[SerializeField]
	private TextMeshProUGUI cardCountText;

	[Header("展品面板引用")]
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

	[Header("敌人面板引用")]
	[SerializeField]
	private RectTransform enemiesRoot;

	[FormerlySerializedAs("exhibitwidgetSpaceX")]
	[SerializeField]
	private float exhibitWidgetSpaceX;

	[FormerlySerializedAs("exhibitwidgetSpaceY")]
	[SerializeField]
	private float exhibitWidgetSpaceY;

	[FormerlySerializedAs("exhibitwidgetRowMax")]
	[SerializeField]
	private int exhibitWidgetRowMax;

	[FormerlySerializedAs("ManaFilterList")]
	[SerializeField]
	private AssociationList<ManaColor, Toggle> manaFilterList;

	[FormerlySerializedAs("TypeFilterList")]
	[SerializeField]
	private AssociationList<CardType, Toggle> typeFilterList;

	[SerializeField]
	private AssociationList<string, Sprite> portraitList;

	[SerializeField]
	private AssociationList<Rarity, Sprite> boothList;

	private readonly Dictionary<string, Toggle> _characterFilterList = new Dictionary<string, Toggle>();

	private readonly Dictionary<int, List<MuseumExhibitWidget>> _exhibitWidgetDic = new Dictionary<int, List<MuseumExhibitWidget>>();

	private readonly Dictionary<int, GameObject> _exhibitLabelDic = new Dictionary<int, GameObject>();

	private List<Card> _lastCardData = new List<Card>();

	private int _lastCardLockCount;

	private const string NEUTRAL_CHARACTER = "Neutral";

	private bool _initialization;

	private CanvasGroup _canvasGroup;

	public bool Initialization()
	{
		if (Singleton<GameMaster>.Instance.CurrentProfile == null)
		{
			return false;
		}
		if (!_initialization)
		{
			IEnumerable<Type> enumerable = SortCardByMana().Intersect(SortCardByType()).Intersect(SortCardByCharacter());
			List<Card> list = new List<Card>();
			int num = 0;
			foreach (Type item in enumerable)
			{
				Card card = Library.CreateCard(item);
				if (!card.Config.IsDebug)
				{
					if (IsCardLocked(card.Id) || !IsCardRevealed(card.Id))
					{
						num++;
					}
					if (card.CanUpgrade)
					{
						list.Add(Library.CreateCard(item, cardUpgradedFilter.isOn));
					}
					else
					{
						list.Add(card);
					}
				}
			}
			SortCardOrder(list);
			cardsScrollRect.ReloadData(new CardsRows(5, list));
			_lastCardData = list;
			_lastCardLockCount = num;
			_initialization = true;
			return true;
		}
		return false;
	}

	public void Awake()
	{
		_characterFilterList.Add("Neutral", characterToggleTemplate);
		characterToggleTemplate.GetComponent<CharacterToggleWidget>().SetCharacter("Tooltip.EntityTitle.Neutral".Localize(), portraitList["Neutral"], isSelectable: true);
		foreach (PlayerUnitConfig item2 in from player in PlayerUnitConfig.AllConfig()
			orderby player.Order
			select player)
		{
			PlayerUnit playerUnit = Library.CreatePlayerUnit(item2.Id);
			Toggle toggle = UnityEngine.Object.Instantiate(characterToggleTemplate, characterToggleLayout);
			_characterFilterList.Add(item2.Id, toggle);
			toggle.GetComponent<CharacterToggleWidget>().SetCharacter(playerUnit.Name, portraitList[item2.Id], item2.IsSelectable);
		}
		characterToggleTemplate.transform.SetAsLastSibling();
		GridLayoutGroup component = characterToggleLayout.GetComponent<GridLayoutGroup>();
		float x = component.cellSize.x;
		float num = component.cellSize.y + component.spacing.y;
		characterToggleLayout.sizeDelta = new Vector2(x, num * (float)(PlayerUnitConfig.AllConfig().Count + 1));
		List<(Type, ExhibitConfig)> source = (from entry in Library.EnumerateExhibitTypes()
			orderby entry.config.Index
			select entry).ToList();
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
			foreach (var item3 in list)
			{
				Type item = item3.Item1;
				MuseumExhibitWidget exhibitWidget = UnityEngine.Object.Instantiate(exhibitWidgetTemplate, exhibitsLayout);
				Exhibit exhibit = Library.CreateExhibit(item);
				exhibitWidget.Exhibit = exhibit;
				list2.Add(exhibitWidget);
				exhibitWidget.Button.onClick.AddListener(() =>
				{
					OnMuseumExhibitClick(exhibitWidget);
				});
			}
			_exhibitWidgetDic.Add(i, list2);
		}
		SimpleTooltipSource.CreateWithGeneralKey(cardStyleFilter.gameObject, "Museum.CardStyleFilter", "Museum.CardStyleTooltip");
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	private void Start()
	{
		cardsPanelToggle.onValueChanged.AddListener(UI_ShowCards);
		exhibitsPanelToggle.onValueChanged.AddListener(UI_ShowExhibits);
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
		_initialization = false;
		Initialization();
	}

	private void SetExhibitWidgetPositionAnim()
	{
		int num = exhibitWidgetRowMax * 2 - 1;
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
				float num8 = ((num7 / 5 >= 1) ? (exhibitWidgetSpaceX * (0.5f + (float)(num7 % 5))) : (exhibitWidgetSpaceX * (float)num7));
				num8 += 100f;
				float num9 = ((num7 / 5 >= 1) ? exhibitWidgetSpaceY : 0f);
				num3 = (float)(-2 * num6) * exhibitWidgetSpaceY - num9 + num2;
				list2[i].GetComponent<CanvasGroup>().alpha = 1f;
				list2[i].GetComponent<RectTransform>().anchoredPosition = new Vector2(num8, num3);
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
	}

	public void ResetCardTab()
	{
		foreach (KeyValuePair<ManaColor, Toggle> manaFilter in manaFilterList)
		{
			manaFilter.Value.SetIsOnWithoutNotify(value: false);
		}
		foreach (KeyValuePair<string, Toggle> characterFilter in _characterFilterList)
		{
			characterFilter.Value.SetIsOnWithoutNotify(value: true);
		}
		foreach (KeyValuePair<CardType, Toggle> typeFilter in typeFilterList)
		{
			typeFilter.Value.SetIsOnWithoutNotify(value: true);
		}
		cardUpgradedFilter.SetIsOnWithoutNotify(value: false);
		cardStyleFilter.SetIsOnWithoutNotify(value: false);
		cardsScrollRect.scrollRect.normalizedPosition = Vector2.one;
		cardsScrollRect.OnValueChangedListener(Vector2.one);
		cardsFilterScrollRect.normalizedPosition = Vector2.one;
		SortCardByFilter();
	}

	public void ResetExhibitTab()
	{
		infoPanelRoot.SetActive(value: false);
		infoExhibitBg.sprite = boothList[Rarity.Common];
		exhibitScrollRect.normalizedPosition = Vector2.one;
	}

	public void SortCardByFilter()
	{
		IEnumerable<Type> enumerable = SortCardByMana().Intersect(SortCardByType()).Intersect(SortCardByCharacter());
		List<Card> list = new List<Card>();
		int num = 0;
		foreach (Type item in enumerable)
		{
			Card card = Library.CreateCard(item);
			if (card.Config.IsDebug)
			{
				continue;
			}
			if (IsCardLocked(card.Id) || !IsCardRevealed(card.Id))
			{
				num++;
			}
			if (!cardStyleFilter.isOn || card.Config.SubIllustrator.Count != 0)
			{
				if (card.CanUpgrade)
				{
					list.Add(Library.CreateCard(item, cardUpgradedFilter.isOn));
				}
				else
				{
					list.Add(card);
				}
			}
		}
		SortCardOrder(list);
		bool flag = false;
		if (num != _lastCardLockCount && _lastCardLockCount != -1)
		{
			flag = true;
		}
		else if (_lastCardData.Count() == list.Count)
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
		_lastCardData = list;
		cardsScrollRect.scrollRect.normalizedPosition = Vector2.one;
		cardCountText.text = "Museum.UnlockAndReveal".Localize() + $" {list.Count - num}/{list.Count}";
	}

	private void SortCardOrder(List<Card> cards)
	{
		cards.Sort(CompareMuseumCard);
	}

	private List<Type> SortCardByCharacter()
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

	private List<Type> SortCardByMana()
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
			if (Enumerable.Contains(array, ManaColor.Any))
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

	private List<Type> SortCardByType()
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

	private int CompareMuseumCard(Card a, Card b)
	{
		return a.Config.Index.CompareTo(b.Config.Index);
	}

	private void HideTabRoot(GameObject root)
	{
		if (root.activeSelf)
		{
			root.GetComponent<CanvasGroup>().DOFade(0f, 0.2f).OnComplete(() =>
			{
				root.gameObject.SetActive(value: false);
			});
		}
	}

	private void ShowTabRoot(GameObject root)
	{
		root.SetActive(value: true);
		root.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f);
	}

	protected override void OnShowing()
	{
		base.OnShowing();
		exhibitsPanelToggle.SetIsOnWithoutNotify(value: false);
		cardsPanelToggle.SetIsOnWithoutNotify(value: true);
		UI_ShowCards();
		cardsScrollRect.ShowWithDelay();
		SetExhibitWidgetPositionAnim();
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Museum);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		GameMaster.PlatformHandler.SetMainMenuInfo(MainMenuStatus.Idle);
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	void IInputActionHandler.OnCancel()
	{
		returnButton.onClick.Invoke();
	}

	public void UI_ShowCards(bool active = true)
	{
		if (active)
		{
			ResetCardTab();
			if (!cardsRoot.gameObject.activeSelf)
			{
				HideTabRoot(exhibitsRoot.gameObject);
				ShowTabRoot(cardsRoot.gameObject);
			}
		}
	}

	public void UI_ShowExhibits(bool active = true)
	{
		if (active && !exhibitsRoot.gameObject.activeSelf)
		{
			HideTabRoot(cardsRoot.gameObject);
			ShowTabRoot(exhibitsRoot.gameObject);
			ResetExhibitTab();
			RefreshExhibits();
		}
	}

	public void UI_ShowEnemies()
	{
		if (!enemiesRoot.gameObject.activeSelf)
		{
			HideTabRoot(cardsRoot.gameObject);
			HideTabRoot(exhibitsRoot.gameObject);
			ShowTabRoot(enemiesRoot.gameObject);
		}
	}

	public static bool IsCardLocked(string cardId)
	{
		return ExpHelper.GetCardUnlockLevel(cardId) > Singleton<GameMaster>.Instance.CurrentProfileLevel;
	}

	public static bool IsCardRevealed(string cardId)
	{
		if (CardConfig.FromId(cardId).Revealable)
		{
			return Singleton<GameMaster>.Instance.CurrentProfile.CardsRevealed.Contains(cardId);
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
}
