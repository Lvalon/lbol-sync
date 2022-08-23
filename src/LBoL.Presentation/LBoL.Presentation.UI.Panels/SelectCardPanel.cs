using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle.Interactions;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class SelectCardPanel : UiPanel<SelectCardPayload>
{
	[SerializeField]
	private Transform cardParent;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private Button cancelButton;

	[SerializeField]
	private TextMeshProUGUI displayText;

	[SerializeField]
	private GameObject displayRoot;

	[SerializeField]
	private CardWidget cardTemplate;

	[SerializeField]
	private GameObject selectParticle;

	[SerializeField]
	private GameObject normalSelectCardRoot;

	[SerializeField]
	private GameObject miniSelectCardRoot;

	[SerializeField]
	private GameObject selectCardLayout;

	[SerializeField]
	private Button checkButton;

	[SerializeField]
	private Image checkIcon;

	[SerializeField]
	private GameObject checkText;

	[SerializeField]
	private CanvasGroup minimizedRoot;

	[SerializeField]
	private Sprite onSprite;

	[SerializeField]
	private Sprite offSprite;

	[SerializeField]
	private float normalDisplayerY;

	[SerializeField]
	private float miniDisplayerY;

	private readonly List<SelectCardWidget> _selectCardWidgets = new List<SelectCardWidget>();

	private readonly List<int> _selectIndexOrder = new List<int>();

	private bool _isMinimized;

	private const float XStart = -2300f;

	private readonly float[] _xDistance = new float[5] { 800f, 800f, 800f, 750f, 700f };

	private const float FlipBackTimeRatio = 0.6f;

	private const float StartDelay = 0.1f;

	private const float FlyInTime = 0.45f;

	private const float PauseTime = 0.1f;

	private const float FlipTime = 0.35f;

	private const float CreateInterval = 0.05f;

	private const float FlipInterval = 0.05f;

	public override PanelLayer Layer => PanelLayer.Top;

	public int Min { get; private set; }

	public int Max { get; private set; }

	public List<Card> SelectedCards { get; private set; }

	public bool IsCanceled { get; private set; }

	public void Awake()
	{
		confirmButton.onClick.AddListener(Confirm);
		cancelButton.onClick.AddListener(Cancel);
		checkButton.onClick.AddListener(() =>
		{
			if (_isMinimized)
			{
				minimizedRoot.alpha = 1f;
				minimizedRoot.blocksRaycasts = true;
				checkText.SetActive(value: false);
				checkIcon.sprite = onSprite;
				UiManager.GetPanel<PlayBoard>().IsTempLocked = false;
				UiManager.GetPanel<VnPanel>().IsTempLocked = false;
			}
			else
			{
				minimizedRoot.alpha = 0f;
				minimizedRoot.blocksRaycasts = false;
				checkText.SetActive(value: true);
				checkIcon.sprite = offSprite;
				UiManager.GetPanel<PlayBoard>().IsTempLocked = true;
				UiManager.GetPanel<VnPanel>().IsTempLocked = true;
			}
			_isMinimized = !_isMinimized;
		});
		cardParent.transform.DestroyChildren();
	}

	protected override void OnEnterGameRun()
	{
		GameRun.InteractionViewer.Register<MiniSelectCardInteraction>(ViewMiniSelect);
		GameRun.InteractionViewer.Register<SelectHandInteraction>(ViewSelectHand);
		GameRun.InteractionViewer.Register<SelectCardInteraction>(ViewSelectPiled);
	}

	protected override void OnLeaveGameRun()
	{
		GameRun.InteractionViewer.Unregister<SelectHandInteraction>(ViewSelectHand);
		GameRun.InteractionViewer.Unregister<SelectCardInteraction>(ViewSelectPiled);
		GameRun.InteractionViewer.Unregister<MiniSelectCardInteraction>(ViewMiniSelect);
	}

	private IEnumerator ViewMiniSelect(MiniSelectCardInteraction interaction)
	{
		selectCardLayout.transform.DestroyChildren();
		miniSelectCardRoot.SetActive(value: true);
		normalSelectCardRoot.SetActive(value: false);
		displayRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, miniDisplayerY);
		confirmButton.gameObject.SetActive(value: false);
		IReadOnlyList<Card> cards = interaction.PendingCards;
		int total = cards.Count;
		if (total > 5)
		{
			total = 5;
			cards = cards.Take(total).ToList();
			Debug.LogError("Too many cards in reward.");
		}
		GameEntity source = interaction.Source;
		if (source != null)
		{
			displayRoot.SetActive(value: true);
			displayText.text = source.Name;
		}
		else
		{
			displayRoot.SetActive(value: false);
		}
		if (interaction.HasSlideInAnimation)
		{
			bool slidePlayed = false;
			DOTween.Sequence().Insert(0f, miniSelectCardRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.2f).From(0f)).SetLink(miniSelectCardRoot)
				.OnComplete(() =>
				{
					foreach (var item4 in cards.WithIndices())
					{
						int i = item4.index;
						Card item3 = item4.elem;
						CardWidget widget2 = UnityEngine.Object.Instantiate(cardTemplate, selectCardLayout.transform);
						widget2.Card = item3;
						widget2.SetCardBack(active: true);
						Transform transform2 = widget2.transform;
						transform2.localPosition = new Vector3(-2300f, 0f, 0f);
						DOTween.Sequence().AppendInterval(0.1f + (float)i * 0.05f).AppendCallback(() =>
						{
							if (!slidePlayed)
							{
								AudioManager.PlayUi("CardSlide");
								slidePlayed = true;
							}
						})
							.Append(transform2.DOLocalMoveX(_xDistance[total - 1] * ((float)i - (float)(total - 1) / 2f), 0.45f).SetEase(Ease.OutCubic))
							.AppendInterval(0.1f + (float)i * 0.05f)
							.AppendCallback(() =>
							{
								AudioManager.PlayUi("CardFlip_" + (5 - total + i + 1));
							})
							.Append(transform2.DOLocalRotate(new Vector3(0f, 90f, 0f), 0.21000001f).SetEase(Ease.OutSine))
							.AppendCallback(() =>
							{
								widget2.SetCardBack(active: false);
							})
							.Append(transform2.DOLocalRotate(Vector3.zero, 0.13999999f).SetEase(Ease.OutQuad))
							.SetAutoKill(autoKillOnCompletion: true)
							.SetUpdate(isIndependentUpdate: true)
							.OnComplete(() =>
							{
								widget2.gameObject.AddComponent<ShowingCard>().SetScale(1f, 1.2f);
								widget2.gameObject.AddComponent<Button>().onClick.AddListener(() =>
								{
									interaction.SelectedCard = widget2.Card;
									Hide();
								});
							});
					}
				});
		}
		else
		{
			DOTween.Sequence().Insert(0f, miniSelectCardRoot.GetComponent<CanvasGroup>().DOFade(1f, 0.4f).From(0f));
			foreach (var item5 in cards.WithIndices())
			{
				int item = item5.index;
				Card item2 = item5.elem;
				CardWidget widget = UnityEngine.Object.Instantiate(cardTemplate, selectCardLayout.transform);
				widget.Card = item2;
				Transform transform = widget.transform;
				float x = _xDistance[total - 1] * ((float)item - (float)(total - 1) / 2f);
				transform.localPosition = new Vector3(x, 0f, 0f);
				widget.gameObject.AddComponent<ShowingCard>().SetScale(1.1f, 1.3f);
				widget.gameObject.AddComponent<Button>().onClick.AddListener(() =>
				{
					interaction.SelectedCard = widget.Card;
					Hide();
				});
			}
		}
		yield return ShowAsync(new SelectCardPayload
		{
			Cards = interaction.PendingCards,
			Min = 1,
			Max = 1,
			CanCancel = interaction.CanCancel
		});
		miniSelectCardRoot.GetComponent<CanvasGroup>().DOFade(0f, 0.2f).From(1f)
			.OnComplete(() =>
			{
				miniSelectCardRoot.SetActive(value: false);
			});
	}

	protected override void OnShowing(SelectCardPayload payload)
	{
		_isMinimized = false;
		checkText.SetActive(value: false);
		checkIcon.sprite = onSprite;
		foreach (SelectCardWidget selectCardWidget2 in _selectCardWidgets)
		{
			UnityEngine.Object.Destroy(selectCardWidget2.gameObject);
		}
		_selectCardWidgets.Clear();
		_selectIndexOrder.Clear();
		cancelButton.gameObject.SetActive(payload.CanCancel);
		Min = payload.Min;
		Max = payload.Max;
		confirmButton.interactable = 0 >= Min;
		SelectedCards = null;
		IsCanceled = false;
		foreach (Card card in payload.Cards)
		{
			CardWidget cardWidget = UnityEngine.Object.Instantiate(cardTemplate, cardParent);
			cardWidget.Card = card;
			cardWidget.gameObject.AddComponent<ShowingCard>().SetScale(1f, 1.2f);
			SelectCardWidget selectCardWidget = cardWidget.gameObject.AddComponent<SelectCardWidget>();
			selectCardWidget.SelectParticle = UnityEngine.Object.Instantiate(selectParticle, selectCardWidget.transform);
			selectCardWidget.SelectParticle.SetActive(value: false);
			selectCardWidget.SelectedChanged += (object sender, EventArgs args) =>
			{
				SelectCardWidget widget = sender as SelectCardWidget;
				if ((object)widget != null)
				{
					if (widget.IsSelected && !_selectIndexOrder.Exists((int t) => t == _selectCardWidgets.IndexOf(widget)))
					{
						_selectIndexOrder.Add(_selectCardWidgets.IndexOf(widget));
					}
					if (!widget.IsSelected)
					{
						_selectIndexOrder.Remove(_selectCardWidgets.IndexOf(widget));
					}
				}
				int num = _selectCardWidgets.Count((SelectCardWidget w) => w.IsSelected);
				if (num > Max)
				{
					_selectCardWidgets[_selectIndexOrder[0]].SetSelected(select: false, notify: false);
					_selectIndexOrder.RemoveAt(0);
				}
				num = _selectCardWidgets.Count((SelectCardWidget w) => w.IsSelected);
				confirmButton.interactable = num >= Min && num <= Max;
			};
			_selectCardWidgets.Add(selectCardWidget);
		}
	}

	protected override void OnHided()
	{
		foreach (SelectCardWidget selectCardWidget in _selectCardWidgets)
		{
			UnityEngine.Object.Destroy(selectCardWidget.gameObject);
		}
		_selectCardWidgets.Clear();
	}

	private void Confirm()
	{
		SelectedCards = new List<Card>();
		foreach (SelectCardWidget selectCardWidget in _selectCardWidgets)
		{
			if (selectCardWidget.IsSelected)
			{
				SelectedCards.Add(selectCardWidget.Card);
			}
		}
		IsCanceled = false;
		Hide();
	}

	private void Cancel()
	{
		IsCanceled = true;
		Hide();
	}

	public IEnumerator ShowAsync(SelectCardPayload payload)
	{
		Show(payload);
		yield return new WaitWhile(() => IsVisible);
	}

	private IEnumerator ViewSelectHand(SelectHandInteraction interaction)
	{
		miniSelectCardRoot.SetActive(value: false);
		normalSelectCardRoot.SetActive(value: true);
		displayRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, normalDisplayerY);
		confirmButton.gameObject.SetActive(value: true);
		GameEntity source = interaction.Source;
		if (source != null)
		{
			displayRoot.SetActive(value: true);
			displayText.text = source.Name;
		}
		else
		{
			displayRoot.SetActive(value: false);
		}
		yield return ShowAsync(new SelectCardPayload
		{
			Cards = interaction.PendingCards,
			Min = interaction.Min,
			Max = interaction.Max,
			CanCancel = interaction.CanCancel
		});
		if (IsCanceled)
		{
			interaction.Cancel();
			yield break;
		}
		interaction.SelectedCards = SelectedCards;
		SelectedCards = null;
	}

	private IEnumerator ViewSelectPiled(SelectCardInteraction interaction)
	{
		miniSelectCardRoot.SetActive(value: false);
		normalSelectCardRoot.SetActive(value: true);
		displayRoot.GetComponent<RectTransform>().anchoredPosition = new Vector2(0f, normalDisplayerY);
		confirmButton.gameObject.SetActive(value: true);
		GameEntity source = interaction.Source;
		if (source != null)
		{
			displayRoot.SetActive(value: true);
			displayText.text = source.Name;
		}
		else if (interaction.Description != null)
		{
			displayText.text = interaction.Description;
		}
		else
		{
			displayRoot.SetActive(value: false);
		}
		yield return ShowAsync(new SelectCardPayload
		{
			Cards = interaction.PendingCards,
			Min = interaction.Min,
			Max = interaction.Max,
			CanCancel = interaction.CanCancel
		});
		if (IsCanceled)
		{
			interaction.Cancel();
			yield break;
		}
		interaction.SelectedCards = SelectedCards;
		SelectedCards = null;
	}
}
