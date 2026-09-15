using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Cards;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using UnityEngine.UI.Extensions;

namespace LBoL.Presentation.UI.Panels;

public sealed class CardDetailPanel : UiPanel<CardDetailPayload>, IInputActionHandler, IScrollHandler, IEventSystemHandler
{
	[Header("资源引用")]
	[SerializeField]
	private Button bg;

	[SerializeField]
	private CardWidget cardDetailWidget;

	[SerializeField]
	private TextMeshProUGUI illustratorText;

	[SerializeField]
	private CanvasGroup subWidgetGroup;

	[SerializeField]
	private RectTransform tooltipParent;

	[SerializeField]
	private EntityTooltipWidget tooltipTemplate;

	[SerializeField]
	private List<CardWidget> relativeCardWidgets;

	[SerializeField]
	private RecordCardCell cardCellTemplate;

	[SerializeField]
	private Transform relativeCellLayout;

	[SerializeField]
	private CanvasGroup tempCardRoot;

	[SerializeField]
	private SwitchWidget upgradeSwitch;

	[SerializeField]
	private Transform packSwitchGroup;

	[SerializeField]
	private SwitchWidget packSwitch;

	[SerializeField]
	private RectTransform cardStylePanelRoot;

	[SerializeField]
	private Button cardStylePanelBg;

	[SerializeField]
	private TextMeshProUGUI cardStyleIllustratorText;

	[SerializeField]
	private Button cardStyleConfirmButton;

	[SerializeField]
	private Button showCardStyleButton;

	[SerializeField]
	private RectTransform cardStyleParent;

	[SerializeField]
	private CanvasGroup bottomRoot;

	[Header("动画参数")]
	[SerializeField]
	private float animDuration = 0.6f;

	[Header("Debug Only")]
	[SerializeField]
	private Button removeCardButton;

	[SerializeField]
	private Button saveImageButton;

	private EntityTooltipWidget _currentTooltip;

	private Card _sourceCard;

	private Card _card;

	private Card _upgradedCard;

	private CanvasGroup _canvasGroup;

	private readonly Dictionary<CardWidget, string> _cardStyleDic = new Dictionary<CardWidget, string>();

	private CardWidget _centerCardStyle;

	private float _maxTooltipWidth;

	private float _maxTooltipHeight;

	private const int MaxRelativeCardCount = 10;

	private bool _preventRightClickHide;

	public override PanelLayer Layer => PanelLayer.Topmost;

	private CardWidget CenterCardStyle
	{
		get
		{
			return _centerCardStyle;
		}
		set
		{
			_centerCardStyle = value;
			cardStyleIllustratorText.text = GetIllustratorText((_cardStyleDic[value] == "") ? value.Card.Config.Illustrator : _cardStyleDic[value]);
		}
	}

	public void Awake()
	{
		bg.onClick.AddListener(Hide);
		bg.gameObject.AddComponent<GamepadNavigationOrigin>();
		Navigation navigation = bg.navigation;
		navigation.mode = Navigation.Mode.None;
		bg.navigation = navigation;
		tooltipTemplate.gameObject.SetActive(value: false);
		(_maxTooltipWidth, _maxTooltipHeight) = tooltipParent.sizeDelta;
		foreach (CardWidget widget in relativeCardWidgets)
		{
			widget.GetComponent<ShowingCardRelative>().AddListener(() =>
			{
				AudioManager.Card(3);
				ShowRelativeCard(widget);
			});
		}
		cardCellTemplate.gameObject.SetActive(value: false);
		upgradeSwitch.AddListener((bool on) =>
		{
			SetData(on ? _upgradedCard : _card, bySwitch: true);
		});
		packSwitch.AddListener(SetPack);
		showCardStyleButton.onClick.AddListener(() =>
		{
			cardStylePanelRoot.gameObject.SetActive(value: true);
			bottomRoot.interactable = false;
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				GamepadNavigationManager.SetOverrideOrigin(cardStyleConfirmButton.gameObject, GetPanelName());
				GamepadNavigationManager.AsnycSelectGameObject(cardStyleConfirmButton.gameObject, forceAsnyc: true);
			}
			GamepadNavigationManager.RefreshSelection();
		});
		cardStylePanelBg.onClick.AddListener(() =>
		{
			cardStylePanelRoot.gameObject.SetActive(value: false);
			bottomRoot.interactable = true;
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				GameObject go = (upgradeSwitch.gameObject.activeInHierarchy ? upgradeSwitch.gameObject : showCardStyleButton.gameObject);
				GamepadNavigationManager.SetOverrideOrigin(go, GetPanelName());
				GamepadNavigationManager.AsnycSelectGameObject(go, forceAsnyc: true);
			}
			GamepadNavigationManager.RefreshSelection();
		});
		cardStyleConfirmButton.onClick.AddListener(() =>
		{
			if (_cardStyleDic.TryGetValue(_centerCardStyle, out var value))
			{
				GameMaster.SetPreferredCardIllustrator(_card.Id, value);
			}
			cardStylePanelRoot.gameObject.SetActive(value: false);
			bottomRoot.interactable = true;
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				GamepadNavigationManager.SetOverrideOrigin(showCardStyleButton.gameObject, GetPanelName());
				GamepadNavigationManager.AsnycSelectGameObject(showCardStyleButton.gameObject, forceAsnyc: true);
			}
			GamepadNavigationManager.RefreshSelection();
			RefreshIllustrator();
		});
		cardStylePanelRoot.gameObject.SetActive(value: false);
		UnityEngine.Object.Destroy(removeCardButton.gameObject);
		UnityEngine.Object.Destroy(saveImageButton.gameObject);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override void OnLocaleChanged()
	{
	}

	protected override void OnShowing(CardDetailPayload payload)
	{
		foreach (CardWidget relativeCardWidget in relativeCardWidgets)
		{
			relativeCardWidget.transform.localScale = Vector3.one;
		}
		_sourceCard = payload.Card;
		(_card, _upgradedCard) = _sourceCard.GetDetailInfoCard();
		SetData(_sourceCard.IsUpgraded ? _upgradedCard : _card, bySwitch: false);
		StartCardAnim(payload.Rect, cardDetailWidget);
		_preventRightClickHide = payload.PreventRightClickHide;
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			GameObject gameObject = null;
			if (upgradeSwitch.gameObject.activeInHierarchy)
			{
				gameObject = upgradeSwitch.gameObject;
			}
			else if (packSwitchGroup.gameObject.activeInHierarchy)
			{
				gameObject = packSwitch.gameObject;
			}
			else if (showCardStyleButton.gameObject.activeInHierarchy)
			{
				gameObject = showCardStyleButton.gameObject;
			}
			if (gameObject != null)
			{
				GamepadNavigationManager.SetOverrideOrigin(gameObject, GetPanelName());
				GamepadNavigationManager.AsnycSelectGameObject(gameObject, forceAsnyc: true);
			}
		}
	}

	protected override void OnShown()
	{
	}

	protected override void OnHiding()
	{
		AudioManager.Card(4);
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
	}

	protected override void OnHided()
	{
		_sourceCard = null;
		_card = null;
		_upgradedCard = null;
	}

	private void StartCardAnim(Component from, Component to)
	{
		subWidgetGroup.DOKill();
		to.transform.position = from.transform.position;
		Vector2 endValue = new Vector2(0f, 150f);
		to.transform.localScale = from.transform.localScale;
		to.GetComponent<RectTransform>().DOAnchorPos(endValue, animDuration).SetEase(Ease.OutCubic)
			.SetAutoKill(autoKillOnCompletion: true)
			.SetUpdate(isIndependentUpdate: true);
		to.transform.DOScale(new Vector3(2f, 2f, 1f), animDuration).SetEase(Ease.OutCubic).SetAutoKill(autoKillOnCompletion: true)
			.SetUpdate(isIndependentUpdate: true);
		TweenerCore<float, float, FloatOptions> tweenerCore = subWidgetGroup.DOFade(1f, 0.4f).From(0f).SetDelay(animDuration)
			.SetAutoKill(autoKillOnCompletion: true)
			.SetUpdate(isIndependentUpdate: true);
		tweenerCore.onPlay = (TweenCallback)Delegate.Combine(tweenerCore.onPlay, (TweenCallback)(() =>
		{
		}));
	}

	private void SetData(Card card, bool bySwitch)
	{
		if (card == null)
		{
			Debug.LogError("[CardDetailPanel] SetData(null)");
			return;
		}
		cardDetailWidget.Card = card;
		cardDetailWidget.name = "Card:" + card.Name;
		RefreshIllustrator();
		SetTooltip(card);
		relativeCellLayout.DestroyChildren();
		foreach (CardWidget relativeCardWidget in relativeCardWidgets)
		{
			relativeCardWidget.gameObject.SetActive(value: false);
		}
		List<Card> list = card.EnumerateRelativeCards().ToList();
		if (list.Count <= relativeCardWidgets.Count)
		{
			foreach (var (index, card2) in list.WithIndices())
			{
				relativeCardWidgets[index].gameObject.SetActive(value: true);
				relativeCardWidgets[index].Card = card2;
				relativeCardWidgets[index].name = "RelativeCard:" + card2.Name;
			}
		}
		else
		{
			if (list.Count > 10)
			{
				list = list.Take(10).ToList();
				Debug.LogWarning($"{card.DebugName} has too many relative cards, showing {10} cards only.");
			}
			foreach (Card item3 in list)
			{
				RecordCardCell recordCardCell = UnityEngine.Object.Instantiate(cardCellTemplate, relativeCellLayout);
				recordCardCell.Card = item3;
				recordCardCell.name = "RelativeCard:" + item3.Name;
				recordCardCell.gameObject.SetActive(value: true);
			}
		}
		if (!bySwitch)
		{
			upgradeSwitch.gameObject.SetActive(card.IsUpgraded || card.CanUpgrade);
			upgradeSwitch.SetValueWithoutNotifier(card.IsUpgraded);
		}
		if (Singleton<GameMaster>.Instance.CurrentGameRun != null || card.Config.Pack.IsNullOrEmpty())
		{
			packSwitchGroup.gameObject.SetActive(value: false);
		}
		else
		{
			packSwitchGroup.gameObject.SetActive(value: true);
			packSwitch.SetValueWithoutNotifier(Singleton<GameMaster>.Instance.CurrentProfile.Settings.Packs.Contains(card.Config.Pack));
		}
		_cardStyleDic.Clear();
		cardStyleParent.DestroyChildren();
		CardWidget defaultWidget = UnityEngine.Object.Instantiate(cardDetailWidget, cardStyleParent);
		defaultWidget.Card = card;
		_cardStyleDic.Add(defaultWidget, "");
		CenterCardStyle = defaultWidget;
		defaultWidget.SetCardIllustrator("");
		GridLayoutGroup component = cardStyleParent.GetComponent<GridLayoutGroup>();
		cardStyleParent.anchoredPosition = new Vector2((0f - component.cellSize.x) / 2f, 150f);
		defaultWidget.gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
		{
			OnCardStyleClick(defaultWidget);
		});
		defaultWidget.transform.localScale = new Vector3(1.5f, 1.5f, 1.5f);
		foreach (var item4 in card.Config.SubIllustrator.WithIndices())
		{
			int item = item4.index;
			string item2 = item4.elem;
			CardWidget widget = UnityEngine.Object.Instantiate(cardDetailWidget, cardStyleParent);
			widget.Card = card;
			_cardStyleDic.Add(widget, item2);
			widget.SetCardIllustrator(item2);
			widget.gameObject.GetOrAddComponent<Button>().onClick.AddListener(() =>
			{
				OnCardStyleClick(widget);
			});
			widget.transform.localScale = new Vector3(1.2f, 1.2f, 1.2f);
		}
	}

	private void SetTooltip(Card card)
	{
		if ((bool)_currentTooltip)
		{
			UnityEngine.Object.Destroy(_currentTooltip.gameObject);
		}
		_currentTooltip = UnityEngine.Object.Instantiate(tooltipTemplate, tooltipParent);
		_currentTooltip.gameObject.SetActive(value: true);
		_currentTooltip.SetCard(card, topLeftAlign: true);
		if (_currentTooltip.RectTransform.sizeDelta.x * _currentTooltip.RectTransform.localScale.x > _maxTooltipWidth)
		{
			float num = Mathf.Max(1f, _maxTooltipWidth / _currentTooltip.RectTransform.sizeDelta.x);
			_currentTooltip.RectTransform.localScale = new Vector3(num, num, 1f);
		}
		if (_currentTooltip.RectTransform.sizeDelta.y * _currentTooltip.RectTransform.localScale.y > _maxTooltipHeight)
		{
			float num2 = Mathf.Max(1f, _maxTooltipHeight / _currentTooltip.RectTransform.sizeDelta.y);
			_currentTooltip.RectTransform.localScale = new Vector3(num2, num2, 1f);
		}
		float num3 = _currentTooltip.RectTransform.sizeDelta.x * _currentTooltip.RectTransform.localScale.x - tooltipTemplate.RectTransform.sizeDelta.x * tooltipTemplate.RectTransform.localScale.x;
		if (num3 > 0f)
		{
			_currentTooltip.RectTransform.localPosition += new Vector3(num3 / 2f, 0f, 0f);
		}
	}

	private void SetPack(bool on)
	{
		GameMaster.SetPack(cardDetailWidget.Card, on);
		SetTooltip(cardDetailWidget.Card);
		cardDetailWidget.RefreshPackSticker();
		foreach (CardWidget relativeCardWidget in relativeCardWidgets)
		{
			if (relativeCardWidget.gameObject.activeSelf)
			{
				relativeCardWidget.RefreshPackSticker();
			}
		}
		foreach (CardWidget item in UnityEngine.Object.FindObjectsByType<CardWidget>(FindObjectsSortMode.None).ToList())
		{
			if (item.gameObject.activeSelf)
			{
				item.RefreshPackSticker();
			}
		}
	}

	private void OnCardStyleClick(CardWidget widget)
	{
		GridLayoutGroup component = cardStyleParent.GetComponent<GridLayoutGroup>();
		int item = _cardStyleDic.WithIndices().FirstOrDefault(((int index, KeyValuePair<CardWidget, string> elem) pair) => pair.elem.Key == widget).index;
		CenterCardStyle = widget;
		cardStyleParent.DOAnchorPosX((0f - component.cellSize.x) / 2f - (float)item * (component.cellSize.x + component.spacing.x), 0.2f);
		foreach (CardWidget key in _cardStyleDic.Keys)
		{
			key.transform.DOKill();
			key.transform.DOScale(1.2f, 0.2f);
		}
		widget.transform.DOScale(1.5f, 0.2f);
	}

	private void RefreshIllustrator()
	{
		showCardStyleButton.gameObject.SetActive(_card.Config.SubIllustrator.Count > 0);
		string preferredCardIllustrator = GameMaster.GetPreferredCardIllustrator(_card);
		if (preferredCardIllustrator != null)
		{
			illustratorText.text = GetIllustratorText(preferredCardIllustrator);
			illustratorText.gameObject.SetActive(value: true);
		}
		else if (_card.Config.Illustrator.IsNullOrEmpty())
		{
			illustratorText.text = "";
			illustratorText.gameObject.SetActive(value: false);
		}
		else
		{
			illustratorText.text = ((!_card.Config.Illustrator.IsNullOrEmpty()) ? GetIllustratorText(_card.Config.Illustrator) : "");
			illustratorText.gameObject.SetActive(value: true);
		}
	}

	private string GetIllustratorText(string id)
	{
		StringBuilder stringBuilder = new StringBuilder();
		stringBuilder.Append("CardDetail.Illustrator".Localize());
		stringBuilder.Append("<font=\"SourceHanSansSC-Regular SDF\" material=\"SourceHanSansSC-Regular SDF Outline\">");
		stringBuilder.Append(id);
		return stringBuilder.ToString();
	}

	public void ShowRelativeCard(RecordCardCell self)
	{
		tempCardRoot.DOKill();
		CardWidget tempCard = UnityEngine.Object.Instantiate(cardDetailWidget, tempCardRoot.transform);
		TweenerCore<float, float, FloatOptions> tweenerCore = tempCardRoot.DOFade(0f, animDuration).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true)
			.From(1f);
		tweenerCore.onKill = (TweenCallback)Delegate.Combine(tweenerCore.onKill, (TweenCallback)(() =>
		{
			UnityEngine.Object.Destroy(tempCard.gameObject);
		}));
		(_card, _upgradedCard) = self.Card.GetDetailInfoCard();
		SetData(self.Card.IsUpgraded ? _upgradedCard : _card, bySwitch: false);
		StartCardAnim(self.GetComponent<RectTransform>(), cardDetailWidget);
	}

	public void ShowRelativeCard(CardWidget self)
	{
		tempCardRoot.DOKill();
		CardWidget tempCard = UnityEngine.Object.Instantiate(cardDetailWidget, tempCardRoot.transform);
		TweenerCore<float, float, FloatOptions> tweenerCore = tempCardRoot.DOFade(0f, animDuration).SetAutoKill(autoKillOnCompletion: true).SetUpdate(isIndependentUpdate: true)
			.From(1f);
		tweenerCore.onKill = (TweenCallback)Delegate.Combine(tweenerCore.onKill, (TweenCallback)(() =>
		{
			UnityEngine.Object.Destroy(tempCard.gameObject);
		}));
		(_card, _upgradedCard) = self.Card.GetDetailInfoCard();
		SetData(self.Card.IsUpgraded ? _upgradedCard : _card, bySwitch: false);
		StartCardAnim(self.GetComponent<RectTransform>(), cardDetailWidget);
	}

	void IInputActionHandler.OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		if (cardStylePanelRoot.gameObject.activeInHierarchy)
		{
			cardStylePanelBg.onClick.Invoke();
		}
		else
		{
			Hide();
		}
	}

	void IInputActionHandler.OnRightClickCancel()
	{
		if (_preventRightClickHide)
		{
			_preventRightClickHide = false;
		}
		else if (cardStylePanelRoot.gameObject.activeInHierarchy)
		{
			cardStylePanelBg.onClick.Invoke();
		}
		else
		{
			Hide();
		}
	}

	public void OnScroll(PointerEventData eventData)
	{
		if (!cardStylePanelRoot.gameObject.activeSelf)
		{
			return;
		}
		int index = _cardStyleDic.WithIndices().FirstOrDefault(((int index, KeyValuePair<CardWidget, string> elem) pair) => pair.elem.Key == _centerCardStyle).index;
		if (eventData.scrollDelta.y < 0f && index < _cardStyleDic.Count - 1)
		{
			OnCardStyleClick(_cardStyleDic.WithIndices().FirstOrDefault(((int index, KeyValuePair<CardWidget, string> elem) pair) => pair.index == index + 1).elem.Key);
		}
		if (eventData.scrollDelta.y > 0f && index > 0)
		{
			OnCardStyleClick(_cardStyleDic.WithIndices().FirstOrDefault(((int index, KeyValuePair<CardWidget, string> elem) pair) => pair.index == index - 1).elem.Key);
		}
	}
}
