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

	private enum OrderStatus
	{
		Index,
		Rarity,
		ManaAmountOrder
	}

	private const int CardsPerRow = 5;

	[Header("分页栏引用")]
	[SerializeField]
	private CommonToggleWidget cardsTab;

	[SerializeField]
	private CommonToggleWidget exhibitsTab;

	[SerializeField]
	private CommonToggleWidget achievementTab;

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
	private CommonToggleWidget cardIndexToggle;

	[SerializeField]
	private CommonToggleWidget cardRarityToggle;

	[SerializeField]
	private CommonToggleWidget cardManaToggle;

	[SerializeField]
	private CommonToggleWidget cardUpgradedToggle;

	[SerializeField]
	private CommonToggleWidget cardStyleToggle;

	[SerializeField]
	private RectTransform characterToggleLayout;

	[SerializeField]
	private Toggle characterToggleTemplate;

	[SerializeField]
	private TextMeshProUGUI cardCountText;

	[SerializeField]
	private AssociationList<ManaColor, Toggle> manaFilterList;

	[SerializeField]
	private AssociationList<CardType, Toggle> typeFilterList;

	[SerializeField]
	private AssociationList<string, Sprite> portraitList;

	[SerializeField]
	private AssociationList<Rarity, Sprite> boothList;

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

	private const float EXHIBIT_WIDGET_SPACE_X = 470f;

	private const float EXHIBIT_WIDGET_SPACE_Y = 280f;

	private const int EXHIBIT_WIDGET_ROW_MAX = 5;

	private readonly Dictionary<string, Toggle> _characterFilterList = new Dictionary<string, Toggle>();

	private readonly Dictionary<int, List<MuseumExhibitWidget>> _exhibitWidgetDic = new Dictionary<int, List<MuseumExhibitWidget>>();

	private readonly Dictionary<int, GameObject> _exhibitLabelDic = new Dictionary<int, GameObject>();

	private List<Card> _lastCardData = new List<Card>();

	private int _lastCardLockCount;

	private const string NEUTRAL_CHARACTER = "Neutral";

	private bool _initialized;

	private CanvasGroup _canvasGroup;

	private static OrderStatus _orderStatus;

	public void Awake()
	{
		_characterFilterList.Add("Neutral", characterToggleTemplate);
		characterToggleTemplate.GetComponent<CharacterToggleWidget>().SetCharacter("Tooltip.EntityTitle.Neutral".Localize(), portraitList["Neutral"], isSelectable: true);
		foreach (PlayerUnit item2 in from player in Library.GetSelectablePlayers()
			orderby player.Config.Order
			select player)
		{
			PlayerUnitConfig config = item2.Config;
			Toggle toggle = UnityEngine.Object.Instantiate(characterToggleTemplate, characterToggleLayout);
			_characterFilterList.Add(config.Id, toggle);
			toggle.GetComponent<CharacterToggleWidget>().SetCharacter(item2.Name, portraitList[config.Id], config.IsSelectable);
		}
		characterToggleTemplate.transform.SetAsLastSibling();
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
		SimpleTooltipSource.CreateWithGeneralKey(cardStyleToggle.gameObject, "Museum.CardStyleFilter", "Museum.CardStyleTooltip");
		_canvasGroup = GetComponent<CanvasGroup>();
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
			if (card.Config.DebugLevel <= 1)
			{
				if (IsCardLocked(card.Id) || !IsCardRevealed(card))
				{
					num++;
				}
				if (card.CanUpgrade)
				{
					list.Add(Library.CreateCard(item, cardUpgradedToggle.toggle.isOn));
				}
				else
				{
					list.Add(card);
				}
			}
		}
		list = SortCards(list);
		cardsScrollRect.ReloadData(new CardsRows(5, list));
		cardCountText.text = "Museum.UnlockAndReveal".Localize() + $" {list.Count - num}/{list.Count}";
		_lastCardData = list;
		_lastCardLockCount = num;
		cardsTab.toggle.onValueChanged.AddListener(CardTabToggle);
		exhibitsTab.toggle.onValueChanged.AddListener(ExhibitTabToggle);
		cardUpgradedToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			RefreshCards();
		});
		cardStyleToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			RefreshCards();
		});
		cardIndexToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrder(on, OrderStatus.Index);
		});
		cardRarityToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrder(on, OrderStatus.Rarity);
		});
		cardManaToggle.toggle.onValueChanged.AddListener((bool on) =>
		{
			CardOrder(on, OrderStatus.ManaAmountOrder);
		});
		_initialized = true;
		return true;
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
		_initialized = false;
		Initialization();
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
		cardUpgradedToggle.toggle.SetIsOnWithoutNotify(value: false);
		cardStyleToggle.toggle.SetIsOnWithoutNotify(value: false);
		cardIndexToggle.toggle.SetIsOnWithoutNotify(value: true);
		cardsScrollRect.scrollRect.normalizedPosition = Vector2.one;
		cardsScrollRect.OnValueChangedListener(Vector2.one);
		cardsFilterScrollRect.normalizedPosition = Vector2.one;
		RefreshCards();
	}

	public void ResetExhibitTab()
	{
		infoPanelRoot.SetActive(value: false);
		infoExhibitBg.sprite = boothList[Rarity.Common];
		exhibitScrollRect.normalizedPosition = Vector2.one;
	}

	public void RefreshCards()
	{
		IEnumerable<Type> enumerable = FilterCardByMana().Intersect(FilterCardByType()).Intersect(FilterCardByCharacter());
		List<Card> list = new List<Card>();
		int num = 0;
		foreach (Type item in enumerable)
		{
			Card card = Library.CreateCard(item);
			if (card.Config.DebugLevel <= 1 && (!cardStyleToggle.toggle.isOn || card.Config.SubIllustrator.Count != 0))
			{
				if (IsCardLocked(card.Id) || !IsCardRevealed(card))
				{
					num++;
				}
				if (card.CanUpgrade)
				{
					list.Add(Library.CreateCard(item, cardUpgradedToggle.toggle.isOn));
				}
				else
				{
					list.Add(card);
				}
			}
		}
		list = SortCards(list);
		bool flag = false;
		if (num != _lastCardLockCount && _lastCardLockCount != -1)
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
		_lastCardData = list;
		cardsScrollRect.scrollRect.normalizedPosition = Vector2.one;
		cardCountText.text = "Museum.UnlockAndReveal".Localize() + $" {list.Count - num}/{list.Count}";
	}

	private static List<Card> SortCards(IEnumerable<Card> cards)
	{
		return _orderStatus switch
		{
			OrderStatus.Index => cards.OrderBy((Card card) => card.Config.Index).ToList(), 
			OrderStatus.Rarity => (from card in cards
				orderby card.Config.Rarity, card.Config.Index
				select card).ToList(), 
			OrderStatus.ManaAmountOrder => (from card in cards
				orderby card.IsForbidden, card.Config.IsXCost, card.Cost.Amount, card.Config.Index
				select card).ToList(), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private void CardOrder(bool on, OrderStatus orderStatus)
	{
		if (on)
		{
			_orderStatus = orderStatus;
			RefreshCards();
		}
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
		CardTabToggle(on: true);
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

	private void CardTabToggle(bool on)
	{
		if (on && !cardsRoot.gameObject.activeSelf)
		{
			ShowTabRoot(cardsRoot.gameObject);
			HideTabRoot(exhibitsRoot.gameObject);
			ResetCardTab();
		}
	}

	private void ExhibitTabToggle(bool on)
	{
		if (on && !exhibitsRoot.gameObject.activeSelf)
		{
			HideTabRoot(cardsRoot.gameObject);
			ShowTabRoot(exhibitsRoot.gameObject);
			ResetExhibitTab();
			RefreshExhibits();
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
}
