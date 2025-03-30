using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Base.Extensions;
using LBoL.Core.Cards;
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
	private TextMeshProUGUI illustratorTitle;

	[SerializeField]
	private TextMeshProUGUI illustratorText;

	[SerializeField]
	private CanvasGroup subWidgetGroup;

	[SerializeField]
	private EntityTooltipWidget tooltipPrefab;

	[SerializeField]
	private List<CardWidget> relativeCardWidgets;

	[SerializeField]
	private CanvasGroup tempCardRoot;

	[SerializeField]
	private SwitchWidget upgradeSwitch;

	[SerializeField]
	private RectTransform cardStylePanelRoot;

	[SerializeField]
	private Button cardStylePanelBg;

	[SerializeField]
	private TextMeshProUGUI cardStyleIllustratorTitle;

	[SerializeField]
	private TextMeshProUGUI cardStyleIllustratorText;

	[SerializeField]
	private Button cardStyleConfirmButton;

	[SerializeField]
	private Button showCardStyleButton;

	[SerializeField]
	private RectTransform cardStyleParent;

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

	private const float MaxTooltipHeight = 1800f;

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
			if (_cardStyleDic[value] == "")
			{
				cardStyleIllustratorText.text = value.Card.Config.Illustrator;
			}
			else
			{
				cardStyleIllustratorText.text = _cardStyleDic[value];
			}
		}
	}

	public void Awake()
	{
		bg.onClick.AddListener(Hide);
		tooltipPrefab.gameObject.SetActive(value: false);
		foreach (CardWidget widget in relativeCardWidgets)
		{
			widget.GetComponent<ShowingCardRelative>().AddListener(() =>
			{
				ShowRelativeCard(widget);
			});
		}
		upgradeSwitch.AddListener((bool value) =>
		{
			SetData(value ? _upgradedCard : _card, bySwitch: true);
		});
		showCardStyleButton.onClick.AddListener(() =>
		{
			cardStylePanelRoot.gameObject.SetActive(value: true);
		});
		cardStylePanelBg.onClick.AddListener(() =>
		{
			cardStylePanelRoot.gameObject.SetActive(value: false);
		});
		cardStyleConfirmButton.onClick.AddListener(() =>
		{
			if (_cardStyleDic.TryGetValue(_centerCardStyle, out var value))
			{
				GameMaster.SetPreferredCardIllustrator(_card.Id, value);
			}
			cardStylePanelRoot.gameObject.SetActive(value: false);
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
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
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
		foreach (CardWidget relativeCardWidget in relativeCardWidgets)
		{
			relativeCardWidget.GetComponent<ShowingCardRelative>().enabled = false;
		}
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
			foreach (CardWidget relativeCardWidget2 in relativeCardWidgets)
			{
				relativeCardWidget2.GetComponent<ShowingCardRelative>().enabled = true;
			}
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
		if (_currentTooltip != null)
		{
			UnityEngine.Object.Destroy(_currentTooltip.gameObject);
		}
		_currentTooltip = UnityEngine.Object.Instantiate(tooltipPrefab, subWidgetGroup.transform);
		_currentTooltip.gameObject.SetActive(value: true);
		_currentTooltip.SetCard(card, topLeftAlign: true);
		if (_currentTooltip.RectTransform.sizeDelta.y * _currentTooltip.RectTransform.localScale.y > 1800f)
		{
			float num = Mathf.Max(1f, 1800f / _currentTooltip.RectTransform.sizeDelta.y);
			_currentTooltip.RectTransform.localScale = new Vector3(num, num, 1f);
		}
		foreach (CardWidget relativeCardWidget in relativeCardWidgets)
		{
			relativeCardWidget.gameObject.SetActive(value: false);
		}
		int num2 = 0;
		foreach (Card item3 in card.EnumerateRelativeCards())
		{
			if (num2 >= relativeCardWidgets.Count())
			{
				Debug.LogWarning(card.DebugName + " has too many relative cards");
				break;
			}
			relativeCardWidgets[num2].gameObject.SetActive(value: true);
			relativeCardWidgets[num2].Card = item3;
			relativeCardWidgets[num2].name = "RelativeCard:" + item3.Name;
			num2++;
		}
		if (!bySwitch)
		{
			upgradeSwitch.gameObject.SetActive(card.IsUpgraded || card.CanUpgrade);
			upgradeSwitch.SetValueWithoutNotifier(card.IsUpgraded);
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
			illustratorText.text = preferredCardIllustrator;
			illustratorTitle.gameObject.SetActive(value: true);
		}
		else if (_card.Config.Illustrator.IsNullOrEmpty())
		{
			illustratorText.text = "";
			illustratorTitle.gameObject.SetActive(value: false);
		}
		else
		{
			illustratorText.text = ((!_card.Config.Illustrator.IsNullOrEmpty()) ? _card.Config.Illustrator : "");
			illustratorTitle.gameObject.SetActive(value: true);
		}
	}

	private void ShowRelativeCard(CardWidget self)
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
		Hide();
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
