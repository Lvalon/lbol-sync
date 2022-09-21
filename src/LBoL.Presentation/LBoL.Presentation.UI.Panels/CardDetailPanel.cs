using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public sealed class CardDetailPanel : UiPanel<CardDetailPayload>, IInputActionHandler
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
	private TextMeshProUGUI sideTipText;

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

	public override PanelLayer Layer => PanelLayer.Topmost;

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
			SetData(value ? _upgradedCard : _card);
		});
		UnityEngine.Object.Destroy(removeCardButton.gameObject);
		UnityEngine.Object.Destroy(saveImageButton.gameObject);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override void OnLocaleChanged()
	{
	}

	public static void ShowWithoutWidget(Vector3 from)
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
		SetData(_sourceCard.IsUpgraded ? _upgradedCard : _card);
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

	private void StartCardAnim(RectTransform from, CardWidget to)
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

	private void SetData(Card card)
	{
		if (card == null)
		{
			Debug.LogError("[CardDetailPanel] SetData(null)");
			return;
		}
		cardDetailWidget.Card = card;
		cardDetailWidget.name = "Card:" + card.Name;
		if (cardDetailWidget.Card.Config.Illustrator != null)
		{
			illustratorText.text = cardDetailWidget.Card.Config.Illustrator;
			illustratorTitle.gameObject.SetActive(value: true);
		}
		else
		{
			illustratorText.text = "";
			illustratorTitle.gameObject.SetActive(value: false);
		}
		if (_currentTooltip != null)
		{
			UnityEngine.Object.Destroy(_currentTooltip.gameObject);
		}
		_currentTooltip = UnityEngine.Object.Instantiate(tooltipPrefab, subWidgetGroup.transform);
		_currentTooltip.gameObject.SetActive(value: true);
		_currentTooltip.SetCard(card);
		foreach (CardWidget relativeCardWidget in relativeCardWidgets)
		{
			relativeCardWidget.gameObject.SetActive(value: false);
		}
		int num = 0;
		foreach (Card item in card.EnumerateRelativeCards())
		{
			if (num >= relativeCardWidgets.Count())
			{
				Debug.LogWarning(card.DebugName + " has too many relative cards");
				break;
			}
			relativeCardWidgets[num].gameObject.SetActive(value: true);
			relativeCardWidgets[num].Card = item;
			relativeCardWidgets[num].name = "RelativeCard:" + item.Name;
			num++;
		}
		upgradeSwitch.gameObject.SetActive(card.IsUpgraded || card.CanUpgrade);
		upgradeSwitch.SetValueWithoutNotifier(card.IsUpgraded);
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
		SetData(self.Card.IsUpgraded ? _upgradedCard : _card);
		StartCardAnim(self.GetComponent<RectTransform>(), cardDetailWidget);
	}

	void IInputActionHandler.OnCancel()
	{
		Hide();
	}
}
