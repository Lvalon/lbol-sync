using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class CardUi : MonoBehaviour
{
	private readonly WeakReference<BattleController> _battle = new WeakReference<BattleController>(null);

	private List<HandCard> _handWidgets = new List<HandCard>();

	private readonly List<CardWidget> _followPlayWidgets = new List<CardWidget>();

	private readonly List<CardWidget> _viewWidget = new List<CardWidget>();

	private readonly List<HandCard> _pendingUseWidgets = new List<HandCard>();

	private readonly List<HandCard> _specialReactingWidgets = new List<HandCard>();

	private RectTransform _rectTransform;

	private PlayBoard _playBoard;

	private float? _nextAdjustCardTime;

	private const float ReshuffleTime = 0.5f;

	private const int AddCardXDistance = 600;

	private const float AddCardInTime = 0.3f;

	private const float AddCardStopTime = 0.3f;

	private const float AddCardOutTime = 0.4f;

	private const float RotateTime = 0.2f;

	private const float AddCardInterval = 0.05f;

	private const float AddCardIntervalSlow = 0.25f;

	private const float PendingUseInterval = 50f;

	private const float PendingUseIntervalFlatMax = 200f;

	private static readonly Vector2 HalfScreenV2 = new Vector2(1920f, 1080f);

	private int _drawCount;

	private int _drawUpperCount;

	private readonly Color _followColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private readonly Color _dreamColor = new Color32(byte.MaxValue, byte.MaxValue, byte.MaxValue, byte.MaxValue);

	private int _discardCount;

	private int _discardUpperCount;

	private int _exileCount;

	private const float FadeInDuration = 0.1f;

	private const float FadeOutDelay = 0.8f;

	private const float WaitTime = 0.5f;

	private const float FadeOutX = 50f;

	private readonly Vector3 _rightOffset = new Vector3(300f, 400f, 0f);

	private readonly Vector3 _leftOffset = new Vector3(-300f, 400f, 0f);

	private const float ViewCardXInterval = 100f;

	[SerializeField]
	private Transform drawRoot;

	[SerializeField]
	private Button drawButton;

	[SerializeField]
	private TextMeshProUGUI drawText;

	[SerializeField]
	private CardZoneUpperCountWidget drawUpperRoot;

	[SerializeField]
	private TextMeshProUGUI drawUpperText;

	[SerializeField]
	private Transform discardRoot;

	[SerializeField]
	private Button discardButton;

	[SerializeField]
	private TextMeshProUGUI discardText;

	[SerializeField]
	private CardZoneUpperCountWidget discardUpperRoot;

	[SerializeField]
	private TextMeshProUGUI discardUpperText;

	[SerializeField]
	private Transform exileRoot;

	[SerializeField]
	private Button exileButton;

	[SerializeField]
	private TextMeshProUGUI exileText;

	[SerializeField]
	private RectTransform cardHandParent;

	[SerializeField]
	private RectTransform cardHandReorderCache;

	[SerializeField]
	private RectTransform cardHoveredParent;

	[SerializeField]
	private RectTransform cardDrawPoint;

	[SerializeField]
	private RectTransform cardPendingUsePoint;

	[SerializeField]
	private RectTransform cardPendingUseCache;

	[SerializeField]
	private RectTransform cardFollowPlayPoint;

	[SerializeField]
	private Transform cardEffectLayer;

	[SerializeField]
	private CardWidget cardPrefab;

	[SerializeField]
	private HandCard handCardPrefab;

	[SerializeField]
	private Transform cardFlyHelperPrefab;

	[SerializeField]
	private CardFlyBrief cardFlyBrief;

	[SerializeField]
	private GameObject cardFlyTrail;

	[SerializeField]
	private GameObject cardUpgrade;

	[SerializeField]
	private AssociationList<TransformCardType, GameObject> pileTransformEffects;

	[SerializeField]
	[Range(0f, 1f)]
	private float curvatureRatio = 0.8f;

	[SerializeField]
	[Range(0f, 45f)]
	private float deltaRotate = 4f;

	[SerializeField]
	private int deltaX = 250;

	[SerializeField]
	private int hoveredY = 280;

	[SerializeField]
	private Vector2 handOffset = new Vector2(0f, -900f);

	[SerializeField]
	private FastDeckViewer fastDrawViewer;

	[SerializeField]
	private FastDeckViewer fastDiscardViewer;

	private BattleController Battle
	{
		get
		{
			if (!_battle.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		set
		{
			_battle.SetTarget(value);
		}
	}

	public int UnpendingHandCount => _handWidgets.Count((HandCard hand) => !hand.PendingUse);

	public List<Vector2> CardBaseV2List { get; } = new List<Vector2>();

	public List<float> CardBaseRotateList { get; } = new List<float>();

	public int DrawCount
	{
		get
		{
			return _drawCount;
		}
		set
		{
			_drawCount = value;
			drawText.text = value.ToString();
		}
	}

	public int DrawUpperCount
	{
		get
		{
			return _drawUpperCount;
		}
		set
		{
			_drawUpperCount = value;
			drawUpperText.text = value.ToString();
		}
	}

	public int DiscardCount
	{
		get
		{
			return _discardCount;
		}
		set
		{
			_discardCount = value;
			discardText.text = value.ToString();
		}
	}

	public int DiscardUpperCount
	{
		get
		{
			return _discardUpperCount;
		}
		set
		{
			_discardUpperCount = value;
			discardUpperText.text = value.ToString();
		}
	}

	public int ExileCount
	{
		get
		{
			return _exileCount;
		}
		set
		{
			_exileCount = value;
			exileText.text = value.ToString();
			if (value > 0)
			{
				exileButton.gameObject.SetActive(value: true);
				exileText.gameObject.SetActive(value: true);
			}
			else
			{
				exileButton.gameObject.SetActive(value: false);
				exileText.gameObject.SetActive(value: false);
			}
		}
	}

	public Vector3 DrawPosition => drawRoot.transform.position;

	public Vector3 DiscardPosition => discardRoot.transform.position;

	public Vector3 ExilePosition => exileRoot.transform.position;

	public Vector3 DrawLocalPosition => drawRoot.transform.localPosition;

	public Vector3 DiscardLocalPosition => discardRoot.transform.localPosition;

	public Vector3 ExileLocalPosition => exileRoot.transform.localPosition;

	private Vector3 PlayCardOffset => new Vector3(100f * (float)(_followPlayWidgets.Count - 1), 0f, 0f);

	public void SelectDrawZone()
	{
		if (drawButton.gameObject.activeInHierarchy && !(Singleton<GamepadNavigationManager>.Instance.GetTopPanel() != "PLAY_BOARD_GROUP"))
		{
			GamepadNavigationManager.AsnycSelectGameObject(drawButton.gameObject);
		}
	}

	public IEnumerable<HandCard> GetUnpendingHands()
	{
		return _handWidgets.Where((HandCard hand) => !hand.PendingUse);
	}

	public void SetPendingCardsAlpha(float alpha)
	{
		foreach (HandCard pendingUseWidget in _pendingUseWidgets)
		{
			pendingUseWidget.CanvasGroup.alpha = alpha;
		}
		foreach (CardWidget followPlayWidget in _followPlayWidgets)
		{
			followPlayWidget.CanvasGroup.alpha = alpha;
		}
	}

	private CardWidget CreateCardWidget(Card card, Transform parent)
	{
		CardWidget cardWidget = UnityEngine.Object.Instantiate(cardPrefab, parent);
		cardWidget.gameObject.name = "Card: " + card.Id;
		cardWidget.Card = card;
		return cardWidget;
	}

	private CardWidget CreateCardWidget(Card card)
	{
		return CreateCardWidget(card, cardHandParent);
	}

	private HandCard CreateHandWidget(Card card)
	{
		return ConvertToHand(CreateCardWidget(card));
	}

	private HandCard ConvertToHand(CardWidget cardWidget)
	{
		HandCard handCard = UnityEngine.Object.Instantiate(handCardPrefab, cardWidget.transform.parent);
		handCard.gameObject.name = "Hand:" + cardWidget.Card.Id;
		Transform transform = handCard.transform;
		Transform transform2 = cardWidget.transform;
		transform.localPosition = transform2.localPosition;
		transform.localScale = transform2.localScale;
		transform.localRotation = transform2.localRotation;
		handCard.CardWidget = cardWidget;
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			cardWidget.GamepadTipBattle.SetActive(value: true);
			cardWidget.GamepadTipNormal.SetActive(value: false);
		}
		else
		{
			cardWidget.GamepadTipBattle.SetActive(value: false);
			cardWidget.GamepadTipNormal.SetActive(value: false);
		}
		transform2.SetParent(handCard.cardRoot);
		transform2.localPosition = Vector3.zero;
		transform2.localScale = Vector3.one;
		cardWidget.ShowManaHand = true;
		handCard.NormalParent = cardHandParent;
		handCard.HoveredParent = cardHoveredParent;
		handCard.ActiveHandParent = _playBoard.ActiveHandParent;
		handCard.SpecialReactingPosition = Vector3.zero;
		handCard.SpecialReactingRotation = Quaternion.identity;
		if (handCard.transform.parent != cardHandParent)
		{
			handCard.transform.SetParent(cardHandParent);
		}
		GamepadCardController gamepadController = cardWidget.GetComponent<GamepadCardController>();
		gamepadController.IsHandCard = true;
		gamepadController.EnableNavigation = true;
		cardWidget.CanvasGroup.interactable = true;
		cardWidget.CanvasGroup.blocksRaycasts = true;
		gamepadController.AddGamepadButton(GamepadButtonKey.X, () =>
		{
			UiManager.GetPanel<CardDetailPanel>().Show(new CardDetailPayload(cardWidget.GetComponent<RectTransform>(), cardWidget.Card, preventRightClickHide: true));
			GamepadNavigationManager.SetOverrideOrigin(gamepadController.CardCursor.gameObject, "PLAY_BOARD_GROUP");
		});
		if (EventSystem.current.currentSelectedGameObject == null)
		{
			GamepadNavigationManager.RefreshSelection();
		}
		return handCard;
	}

	public HandCard FindHandWidget(Card card)
	{
		return _handWidgets.FirstOrDefault((HandCard hand) => hand.Card == card);
	}

	public CardWidget FindFollowPlayWidget(Card card)
	{
		return _followPlayWidgets.FirstOrDefault((CardWidget c) => c.Card == card);
	}

	public CardWidget FindViewWidget(Card card)
	{
		return _viewWidget.FirstOrDefault((CardWidget c) => c.Card == card);
	}

	private HandCard ExtractHandWidget(Card card)
	{
		HandCard handCard = FindHandWidget(card);
		if (handCard != null)
		{
			if (handCard.PendingUse)
			{
				if (!_pendingUseWidgets.Remove(handCard))
				{
					Debug.LogWarning("[CardUi] Removing pending use " + card.DebugName + " from pendingWidgets failed");
				}
				else
				{
					handCard.CanvasGroup.alpha = 1f;
				}
			}
			if (!_handWidgets.Remove(handCard))
			{
				Debug.LogWarning("[CardUi] Removing " + card.DebugName + " from handWidgets failed");
			}
		}
		return handCard;
	}

	private static void FastRemoveHand(HandCard hand)
	{
		hand.transform.DOLocalMoveY(-100f, 0.2f).SetRelative().SetLink(hand.gameObject)
			.OnComplete(() =>
			{
				UnityEngine.Object.Destroy(hand.gameObject);
			});
	}

	private static void FastRemoveCard(CardWidget card)
	{
		card.transform.DOLocalMoveY(-100f, 0.2f).SetRelative().SetLink(card.gameObject)
			.OnComplete(() =>
			{
				UnityEngine.Object.Destroy(card.gameObject);
			});
	}

	public void CancelUse(Card card)
	{
		HandCard handCard = FindHandWidget(card);
		if ((bool)handCard)
		{
			handCard.IsActiveHand = false;
			handCard.PendingUse = false;
			if (!_pendingUseWidgets.Remove(handCard))
			{
				Debug.LogError("[CardUi] Remove hand " + card.DebugName + " from pendingUseWidgets failed.");
			}
			else
			{
				handCard.CanvasGroup.alpha = 1f;
			}
			AdjustPendingCardsLocation();
			AdjustCardsPosition();
			handCard.CancelUse();
		}
	}

	public void CardReturnToHand(Card card)
	{
		HandCard handCard = FindHandWidget(card);
		if ((bool)handCard)
		{
			handCard.SetToInactiveWithoutAudio();
			handCard.PendingUse = false;
			if (!_pendingUseWidgets.Remove(handCard))
			{
				Debug.LogError("[CardUi] Remove hand " + card.DebugName + " from pendingUseWidgets failed.");
			}
			else
			{
				handCard.CanvasGroup.alpha = 1f;
			}
			AdjustPendingCardsLocation();
			AdjustCardsPosition(reOrder: true);
			handCard.ReturnToHand();
		}
	}

	public void PlaySummonEffect(Card card)
	{
		HandCard handCard = FindHandWidget(card);
		if ((bool)handCard)
		{
			handCard.Summon();
			return;
		}
		CardWidget cardWidget = FindFollowPlayWidget(card);
		if ((bool)cardWidget)
		{
			cardWidget.Summon();
		}
	}

	private IEnumerator InternalViewDrawCard(Card card, CardTransitionType transitionType)
	{
		switch (transitionType)
		{
		case CardTransitionType.SpecialEnd:
		{
			HandCard endingHand = FindHandWidget(card);
			if ((bool)endingHand)
			{
				yield return new WaitForSecondsRealtime(0.3f);
				endingHand.SpecialReacting = false;
				AdjustCardsPosition();
				RefreshAllCardsEdge();
			}
			yield break;
		}
		default:
			Debug.LogError(string.Format("[{0}] Cannot recognize transition type of {1}: {2}", "CardUi", "DrawCardAction", transitionType));
			break;
		case CardTransitionType.Normal:
		case CardTransitionType.SpecialBegin:
			break;
		}
		RefreshDrawCount();
		AudioManager.PlayUi("CardDraw");
		HandCard handCard = CreateHandWidget(card);
		Transform transform = handCard.transform;
		transform.localPosition = cardDrawPoint.localPosition;
		transform.localScale = cardDrawPoint.localScale;
		_handWidgets.Add(handCard);
		if (transitionType == CardTransitionType.Normal)
		{
			AdjustCardsPosition();
			RefreshAllCardsEdge();
		}
		else
		{
			handCard.SpecialReacting = true;
		}
		RefreshAll();
	}

	private IEnumerator SimpleCardFlyEffect(CardZone from, CardZone to, float time = 0.2f)
	{
		Vector3 localPosition = from switch
		{
			CardZone.Draw => DrawLocalPosition, 
			CardZone.Discard => DiscardLocalPosition, 
			CardZone.Exile => ExileLocalPosition, 
			_ => throw new ArgumentOutOfRangeException("from", from, null), 
		};
		Vector3 endValue = to switch
		{
			CardZone.Draw => DrawLocalPosition, 
			CardZone.Discard => DiscardLocalPosition, 
			CardZone.Exile => ExileLocalPosition, 
			_ => throw new ArgumentOutOfRangeException("from", from, null), 
		};
		Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
		parent.localPosition = localPosition;
		CardFlyBrief clone = UnityEngine.Object.Instantiate(cardFlyBrief, parent);
		parent.DOLocalMove(endValue, time).SetEase(Ease.InSine).SetLink(parent.gameObject)
			.OnComplete(() =>
			{
				clone.CloseCard();
				UnityEngine.Object.Destroy(parent.gameObject, 0.5f);
			});
		yield return new WaitForSecondsRealtime(0.05f);
	}

	private IEnumerator ShowCardMoveRunner(Card card, int index, int total)
	{
		if (index > 10)
		{
			yield return SimpleCardFlyEffect(CardZone.Draw, CardZone.Discard);
			yield break;
		}
		Vector3 drawLocalPosition = DrawLocalPosition;
		Vector3 endPosition = DiscardLocalPosition;
		float num = 600f;
		int num2 = Math.Min(10, total);
		if (total > 5)
		{
			num = 2400f / (float)num2;
		}
		CardWidget cardWidget = CreateCardWidget(card, cardEffectLayer);
		Transform trans = cardWidget.transform;
		trans.localPosition = drawLocalPosition;
		trans.localScale = new Vector3(0.2f, 0.2f);
		AudioManager.PlayUi("CardAppear");
		DOTween.Sequence().Join(trans.DOLocalMove(new Vector3(num * ((float)index - (float)(num2 - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine)
			.Join(trans.DOScale(Vector3.one, 0.3f))
			.AppendInterval(0.3f)
			.SetUpdate(isIndependentUpdate: true)
			.OnComplete(() =>
			{
				AudioManager.PlayUi("CardFly");
				Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
				parent.localPosition = trans.localPosition;
				trans.SetParent(parent);
				GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, parent);
				int num3 = UnityEngine.Random.Range(200, 400);
				DOTween.Sequence().Join(parent.DOLocalMove(endPosition, 0.4f).SetEase(Ease.InSine)).Join(trans.DOLocalRotate(new Vector3(0f, 0f, -500f), 0.2f, RotateMode.FastBeyond360))
					.Join(trans.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f))
					.Join(trans.DOLocalMoveY(num3, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
						.SetLoops(2, LoopType.Yoyo))
					.Join(gameObject.transform.DOLocalMoveY(num3, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
						.SetLoops(2, LoopType.Yoyo))
					.SetUpdate(isIndependentUpdate: true)
					.OnComplete(() =>
					{
						UnityEngine.Object.Destroy(cardWidget.gameObject);
						ImageBlink(discardButton.image);
						RefreshDiscardCount();
						UnityEngine.Object.Destroy(parent.gameObject, 0.2f);
					});
			});
		yield return new WaitForSecondsRealtime(0.05f);
	}

	private IEnumerator ViewDrawCard(DrawCardAction action)
	{
		return InternalViewDrawCard(action.Args.Card, action.TransitionType);
	}

	private IEnumerator ViewDrawSelectedCard(DrawSelectedCardAction action)
	{
		return InternalViewDrawCard(action.Args.Card, action.TransitionType);
	}

	private IEnumerator ViewDiscard(DiscardAction action)
	{
		Card card = action.Args.Card;
		CardZone sourceZone = action.SourceZone;
		if (action.TransitionType == CardTransitionType.Normal)
		{
			if (sourceZone == CardZone.Hand || sourceZone == CardZone.PlayArea)
			{
				HandCard handCard = ExtractHandWidget(card);
				if ((bool)handCard)
				{
					yield return MoveCardToDiscard(handCard, action.Cause != ActionCause.TurnEnd);
				}
				else
				{
					Debug.LogError("[CardUi] Discarding hand card " + card.DebugName + ": widget not found.");
				}
			}
			else
			{
				yield return SimpleCardFlyEffect(action.SourceZone, CardZone.Discard);
			}
		}
		else if (action.TransitionType == CardTransitionType.SpecialBegin)
		{
			if (sourceZone == CardZone.Hand || sourceZone == CardZone.PlayArea)
			{
				HandCard handCard2 = ExtractHandWidget(card);
				if ((bool)handCard2)
				{
					_specialReactingWidgets.Add(handCard2);
					handCard2.SpecialReacting = true;
					yield return new WaitForSecondsRealtime(0.3f);
				}
				else
				{
					Debug.LogError("[CardUi] Discarding hand card " + card.DebugName + ": widget not found.");
				}
			}
			else
			{
				Debug.Log("[CardUi] Discarding '" + card.DebugName + "' special reacting, visual not implemented");
			}
		}
		else if (action.TransitionType == CardTransitionType.SpecialEnd)
		{
			HandCard handCard3 = _specialReactingWidgets.FirstOrDefault((HandCard w) => w.Card == card);
			if ((bool)handCard3)
			{
				_specialReactingWidgets.Remove(handCard3);
				yield return MoveCardToDiscard(handCard3, action.Cause != ActionCause.TurnEnd);
			}
			else
			{
				Debug.Log("[CardUi] Discarding '" + card.DebugName + "' special reacted: widget not found.");
			}
		}
		RefreshAll();
	}

	private IEnumerator MoveCardToDrawZone(HandCard hand)
	{
		if ((bool)hand)
		{
			_playBoard.CancelTargetSelectingIfCardIs(hand);
			StartCoroutine(PlayDiscardEffect());
			AdjustCardsPosition();
			RefreshAllCardsEdge();
		}
		yield return new WaitForSecondsRealtime(0.05f);
		RefreshAll();
		RefreshDrawCount();
		IEnumerator PlayDiscardEffect()
		{
			hand.IsDisappearing = true;
			Transform transform = hand.transform;
			Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
			parent.localPosition = transform.localPosition;
			transform.SetParent(parent);
			GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, parent);
			Sequence sequence = DOTween.Sequence();
			sequence.Join(parent.DOLocalMove(DrawLocalPosition, 0.4f).SetEase(Ease.InSine));
			sequence.Join(transform.DOLocalRotate(new Vector3(0f, 0f, 460f), 0.2f, RotateMode.FastBeyond360));
			sequence.Join(transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
			int num = UnityEngine.Random.Range(100, 300);
			sequence.Join(transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			sequence.Join(gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			ImageBlink(drawButton.image);
			UnityEngine.Object.Destroy(hand.gameObject);
			UnityEngine.Object.Destroy(parent.gameObject, 0.2f);
		}
	}

	private IEnumerator MoveCardToDrawZone(CardWidget widget)
	{
		if ((bool)widget)
		{
			if (_followPlayWidgets.Contains(widget))
			{
				_followPlayWidgets.Remove(widget);
			}
			StartCoroutine(PlayDiscardEffect());
		}
		yield return new WaitForSecondsRealtime(0.05f);
		RefreshDrawCount();
		IEnumerator PlayDiscardEffect()
		{
			Transform transform = widget.transform;
			Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
			parent.localPosition = transform.localPosition;
			transform.SetParent(parent);
			GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, parent);
			Sequence sequence = DOTween.Sequence();
			sequence.Join(parent.DOLocalMove(DrawLocalPosition, 0.4f).SetEase(Ease.InSine));
			sequence.Join(transform.DOLocalRotate(new Vector3(0f, 0f, 460f), 0.2f, RotateMode.FastBeyond360));
			sequence.Join(transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
			int num = UnityEngine.Random.Range(100, 300);
			sequence.Join(transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			sequence.Join(gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			ImageBlink(drawButton.image);
			UnityEngine.Object.Destroy(widget.gameObject);
			UnityEngine.Object.Destroy(parent.gameObject, 0.2f);
		}
	}

	private IEnumerator MoveCardToDiscard(HandCard hand, bool adjustCardsPosition)
	{
		if ((bool)hand)
		{
			_playBoard.CancelTargetSelectingIfCardIs(hand);
			StartCoroutine(PlayDiscardEffect());
			AdjustPendingCardsLocation();
			if (adjustCardsPosition)
			{
				AdjustCardsPosition();
			}
			else
			{
				DelayedAdjustCardsPosition();
			}
			RefreshAllCardsEdge();
		}
		yield return new WaitForSecondsRealtime(0.05f);
		RefreshAll();
		RefreshDiscardCount();
		IEnumerator PlayDiscardEffect()
		{
			hand.IsDisappearing = true;
			Transform transform = hand.transform;
			Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
			parent.localPosition = transform.localPosition;
			transform.SetParent(parent);
			GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, parent);
			AudioManager.PlayUi("CardFly");
			Sequence sequence = DOTween.Sequence();
			sequence.Join(parent.DOLocalMove(DiscardLocalPosition, 0.4f).SetEase(Ease.InSine));
			sequence.Join(transform.DOLocalRotate(new Vector3(0f, 0f, hand.PendingUse ? (-500) : (-460)), 0.2f, RotateMode.FastBeyond360));
			sequence.Join(transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
			int num = (hand.PendingUse ? UnityEngine.Random.Range(100, 200) : UnityEngine.Random.Range(100, 300));
			sequence.Join(transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			sequence.Join(gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			yield return sequence.SetUpdate(isIndependentUpdate: true).SetAutoKill(autoKillOnCompletion: true).SetTarget(this)
				.WaitForCompletion();
			ImageBlink(discardButton.image);
			UnityEngine.Object.Destroy(hand.gameObject);
			UnityEngine.Object.Destroy(parent.gameObject, 0.5f);
		}
	}

	private IEnumerator MoveCardToDiscard(CardWidget widget)
	{
		if ((bool)widget)
		{
			if (_followPlayWidgets.Contains(widget))
			{
				_followPlayWidgets.Remove(widget);
			}
			StartCoroutine(PlayDiscardEffect());
		}
		yield return new WaitForSecondsRealtime(0.05f);
		RefreshDiscardCount();
		IEnumerator PlayDiscardEffect()
		{
			Transform transform = widget.transform;
			Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
			parent.localPosition = transform.localPosition;
			transform.SetParent(parent);
			GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, parent);
			AudioManager.PlayUi("CardFly");
			Sequence sequence = DOTween.Sequence();
			sequence.Join(parent.DOLocalMove(DiscardLocalPosition, 0.4f).SetEase(Ease.InSine));
			sequence.Join(transform.DOLocalRotate(new Vector3(0f, 0f, -500f), 0.2f, RotateMode.FastBeyond360));
			sequence.Join(transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
			int num = UnityEngine.Random.Range(100, 200);
			sequence.Join(transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			sequence.Join(gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			yield return sequence.SetUpdate(isIndependentUpdate: true).SetAutoKill(autoKillOnCompletion: true).SetTarget(this)
				.WaitForCompletion();
			ImageBlink(discardButton.image);
			UnityEngine.Object.Destroy(widget.gameObject);
			UnityEngine.Object.Destroy(parent.gameObject, 0.5f);
		}
	}

	private IEnumerator ViewExileCard(ExileCardAction action)
	{
		Card card = action.Args.Card;
		CardZone sourceZone = action.SourceZone;
		if (action.TransitionType == CardTransitionType.Normal)
		{
			switch (sourceZone)
			{
			case CardZone.Hand:
			case CardZone.PlayArea:
			{
				HandCard handCard = ExtractHandWidget(action.Args.Card);
				if ((bool)handCard)
				{
					_playBoard.CancelTargetSelectingIfCardIs(handCard);
					handCard.IsDisappearing = true;
					handCard.Exile();
					AdjustPendingCardsLocation();
					DelayedAdjustCardsPosition();
					RefreshAllCardsEdge();
					yield return new WaitForSecondsRealtime(0.05f);
				}
				else
				{
					Debug.LogError($"[CardUi] Exiling '{card.DebugName}' from {sourceZone}: widget not found.");
				}
				break;
			}
			case CardZone.FollowArea:
			{
				CardWidget cardWidget2 = FindFollowPlayWidget(card);
				if ((bool)cardWidget2)
				{
					cardWidget2.Exile();
					_followPlayWidgets.Remove(cardWidget2);
					yield return new WaitForSecondsRealtime(0.05f);
				}
				else
				{
					Debug.LogError($"[CardUi] Exiling '{card.DebugName}' from {sourceZone}: widget not found.");
				}
				break;
			}
			default:
			{
				Sequence s = DOTween.Sequence();
				HandCard cardWidget = CreateHandWidget(card);
				Transform transform = cardWidget.transform;
				transform.position = sourceZone switch
				{
					CardZone.Draw => DrawPosition, 
					CardZone.Discard => DiscardPosition, 
					_ => CameraController.ScenePositionToWorldPositionInUI(Vector3.zero), 
				};
				transform.localScale = new Vector3(0.2f, 0.2f);
				s.Join(transform.DOScale(Vector3.one, 0.3f));
				cardWidget.IsDisappearing = true;
				cardWidget.CardWidget.ShowManaHand = false;
				if (action.ManyCardAction != null)
				{
					int num = CollectionsExtensions.IndexOf(action.ManyCardAction.Cards, card);
					int num2 = action.ManyCardAction.Cards.Length;
					int num3 = 600;
					float time = 0.3f;
					if (num2 > 11)
					{
						time = 0.075f;
						int num4 = 0;
						for (num = 0; num < 5; num++)
						{
							num4 += UnityEngine.Random.Range(-3, 3);
						}
						transform.localEulerAngles = new Vector3(0f, 0f, num4);
						s.Join(transform.DOLocalMove(new Vector3(UnityEngine.Random.Range(-1500, 1500), UnityEngine.Random.Range(-600, 600)), 0.3f)).SetEase(Ease.OutSine);
					}
					else if (num2 > 4)
					{
						num3 = 600 - (num2 - 4) * 40;
						time = 0.15f;
						s.Join(transform.DOLocalMove(new Vector3((float)num3 * ((float)num - (float)(num2 - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
					}
					else
					{
						s.Join(transform.DOLocalMove(new Vector3((float)num3 * ((float)num - (float)(num2 - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
					}
					yield return new WaitForSecondsRealtime(time);
				}
				else
				{
					s.Join(transform.DOLocalMove(Vector3.zero, 0.3f)).SetEase(Ease.OutSine);
					yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
				}
				cardWidget.Exile();
				break;
			}
			}
			RefreshAll();
			RefreshAllZoneCount();
		}
		else if (action.TransitionType == CardTransitionType.SpecialBegin)
		{
			if (sourceZone == CardZone.Hand || sourceZone == CardZone.PlayArea)
			{
				HandCard handCard2 = ExtractHandWidget(action.Args.Card);
				if ((bool)handCard2)
				{
					_playBoard.CancelTargetSelectingIfCardIs(handCard2);
					handCard2.SpecialReacting = true;
					_specialReactingWidgets.Add(handCard2);
					yield return new WaitForSecondsRealtime(0.3f);
				}
			}
			else
			{
				Debug.Log($"[CardUi] Exiling '{card.DebugName}' from {sourceZone} special reacting, visual not implemented");
			}
			RefreshAll();
			RefreshAllZoneCount();
		}
		else
		{
			if (action.TransitionType != CardTransitionType.SpecialEnd)
			{
				yield break;
			}
			if (sourceZone == CardZone.Hand || sourceZone == CardZone.PlayArea)
			{
				HandCard cardWidget = _specialReactingWidgets.FirstOrDefault((HandCard w) => w.Card == action.Args.Card);
				if ((bool)cardWidget)
				{
					cardWidget.IsDisappearing = true;
					cardWidget.SpecialReacting = false;
					cardWidget.Exile();
					AdjustPendingCardsLocation();
					AdjustCardsPosition();
					RefreshAllCardsEdge();
					yield return new WaitForSecondsRealtime(0.05f);
					_specialReactingWidgets.Remove(cardWidget);
				}
				else
				{
					Debug.LogError($"[CardUi] Exiling '{card.DebugName}' from {sourceZone}: widget not found.");
				}
			}
			else
			{
				Debug.Log($"[CardUi] Exiling '{action.Args.Card.DebugName}' from {sourceZone} special reacted, visual not implemented");
			}
			RefreshAll();
		}
	}

	private IEnumerator ViewRemoveCard(RemoveCardAction action)
	{
		Card card = action.Args.Card;
		HandCard handCard = ExtractHandWidget(card);
		if ((bool)handCard)
		{
			_playBoard.CancelTargetSelectingIfCardIs(handCard);
			handCard.Remove();
			AdjustPendingCardsLocation();
			AdjustCardsPosition();
			RefreshAllCardsEdge();
			yield return new WaitForSecondsRealtime(0.1f);
		}
		else
		{
			CardWidget cardWidget = FindFollowPlayWidget(card);
			if ((bool)cardWidget)
			{
				cardWidget.Remove();
				_followPlayWidgets.Remove(cardWidget);
				yield return new WaitForSecondsRealtime(0.05f);
			}
		}
		RefreshAll();
		RefreshAllZoneCount();
	}

	private IEnumerator ViewTransformCard(TransformCardAction action)
	{
		switch (action.Args.DestinationCard.Zone)
		{
		case CardZone.Hand:
		{
			HandCard handCard = FindHandWidget(action.Args.SourceCard);
			if ((bool)handCard)
			{
				_playBoard.CancelTargetSelectingIfCardIs(handCard);
				handCard.CardWidget.Card = action.Args.DestinationCard;
				handCard.TransformEffect(action.PresentationType);
				AdjustPendingCardsLocation();
				AdjustCardsPosition();
				RefreshAllCardsEdge();
				yield return new WaitForSecondsRealtime(0.1f);
			}
			RefreshAll();
			RefreshAllZoneCount();
			break;
		}
		case CardZone.Draw:
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(pileTransformEffects[action.PresentationType], drawButton.transform);
			gameObject2.GetComponentInChildren<ParticleSystem>().Play(withChildren: true);
			UnityEngine.Object.Destroy(gameObject2, 3f);
			break;
		}
		case CardZone.Discard:
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(pileTransformEffects[action.PresentationType], discardButton.transform);
			gameObject.GetComponentInChildren<ParticleSystem>().Play(withChildren: true);
			UnityEngine.Object.Destroy(gameObject, 3f);
			break;
		}
		}
	}

	private IEnumerator ViewRetain(RetainAction action)
	{
		Card card = action.Args.Card;
		if (action.TransitionType == CardTransitionType.Normal)
		{
			yield break;
		}
		if (action.TransitionType == CardTransitionType.SpecialBegin)
		{
			HandCard handCard = FindHandWidget(card);
			if (handCard == null)
			{
				Debug.LogError("[CardUi] Cannot get retaining card " + card.DebugName + " from hand");
			}
			handCard.SpecialReacting = true;
			_specialReactingWidgets.Add(handCard);
			yield return new WaitForSecondsRealtime(0.3f);
		}
		else if (action.TransitionType == CardTransitionType.SpecialEnd)
		{
			HandCard widget = _specialReactingWidgets.FirstOrDefault((HandCard w) => w.Card == action.Args.Card);
			if (widget != null)
			{
				yield return new WaitForSecondsRealtime(0.3f);
				widget.SpecialReacting = false;
				_specialReactingWidgets.Remove(widget);
			}
		}
	}

	private IEnumerator ViewReshuffle(ReshuffleAction action)
	{
		if (GameMaster.ShowBriefHint && GameMaster.ShouldShowHint("EmptyDrawZone"))
		{
			yield return UiManager.GetPanel<HintPanel>().ShowAsync(new HintPayload
			{
				HintKey = "EmptyDrawZone"
			});
		}
		if (DiscardCount > 0)
		{
			AudioManager.PlayUi("CardReshuffle");
			int count = Math.Min(DiscardCount, 10);
			for (int i = 0; i < count; i++)
			{
				AudioManager.PlayUi("CardFly");
				Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
				parent.localPosition = DiscardLocalPosition;
				CardFlyBrief clone = UnityEngine.Object.Instantiate(cardFlyBrief, parent);
				Transform target = clone.transform;
				parent.DOLocalMove(DrawLocalPosition, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
				{
					clone.CloseCard();
					UnityEngine.Object.Destroy(parent.gameObject, 0.5f);
				});
				int num = UnityEngine.Random.Range(100, 300);
				target.DOLocalMoveY(num, 0.25f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo);
				yield return new WaitForSecondsRealtime(0.05f);
			}
			yield return new WaitForSecondsRealtime(0.3f);
			RefreshAllZoneCount();
		}
		RefreshAll();
	}

	private IEnumerator ViewAddCardsToHand(AddCardsToHandAction action)
	{
		float interval = action.PresentationType switch
		{
			AddCardsType.Normal => 0.05f, 
			AddCardsType.OneByOne => 0.25f, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Vector3? vector = _playBoard.FindActionSourceWorldPosition(action.Source);
		List<Card> list = action.Args.Cards.ToList();
		List<CardWidget> list2 = new List<CardWidget>();
		Vector3 drawLocalPosition = DrawLocalPosition;
		Vector3 endPosition = DiscardLocalPosition;
		Sequence s = DOTween.Sequence();
		int count = list.Count;
		float num = 600f;
		if (count > 5)
		{
			num = 2400f / (float)count;
		}
		AudioManager.PlayUi("CardAppear");
		for (int i = 0; i < count; i++)
		{
			Card card = list[i];
			CardWidget cardWidget = CreateCardWidget(card, _rectTransform);
			list2.Add(cardWidget);
			Transform transform = cardWidget.transform;
			if (vector.HasValue)
			{
				Vector3 valueOrDefault = vector.GetValueOrDefault();
				transform.position = valueOrDefault;
			}
			else
			{
				transform.localPosition = drawLocalPosition;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = interval * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(num * ((float)i - (float)(count - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		List<CardWidget> failList = new List<CardWidget>();
		foreach (CardWidget item3 in list2)
		{
			if (item3.Card.Zone == CardZone.Hand)
			{
				_handWidgets.Add(ConvertToHand(item3));
			}
			else
			{
				failList.Add(item3);
			}
		}
		AdjustCardsPosition();
		RefreshAll();
		RefreshAllCardsEdge();
		CheckKickerPrefer(action.Args.Cards);
		if (failList.Count > 0)
		{
			StartCoroutine(EndRunner());
		}
		IEnumerator EndRunner()
		{
			AudioManager.PlayUi("CardFly");
			Sequence sequence = DOTween.Sequence();
			List<Transform> parents = new List<Transform>();
			foreach (var item4 in failList.WithIndices())
			{
				int item = item4.index;
				CardWidget item2 = item4.elem;
				float atPosition2 = interval * (float)item;
				Transform transform2 = item2.transform;
				Transform transform3 = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
				parents.Add(transform3);
				transform3.localPosition = transform2.localPosition;
				transform2.SetParent(transform3);
				GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, transform3);
				sequence.Insert(atPosition2, transform3.DOLocalMove(endPosition, 0.4f).SetEase(Ease.InSine));
				sequence.Insert(atPosition2, transform2.DOLocalRotate(new Vector3(0f, 0f, -500f), 0.2f, RotateMode.FastBeyond360));
				sequence.Insert(atPosition2, transform2.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
				int num2 = UnityEngine.Random.Range(200, 400);
				sequence.Insert(atPosition2, transform2.DOLocalMoveY(num2, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
				sequence.Insert(atPosition2, gameObject.transform.DOLocalMoveY(num2, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
			}
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			foreach (CardWidget item5 in list2)
			{
				UnityEngine.Object.Destroy(item5.gameObject);
			}
			ImageBlink(discardButton.image);
			RefreshDiscardCount();
			foreach (Transform item6 in parents)
			{
				UnityEngine.Object.Destroy(item6.gameObject, 0.2f);
			}
		}
	}

	private IEnumerator ViewAddCardsToDrawZone(AddCardsToDrawZoneAction action)
	{
		float interval = action.PresentationType switch
		{
			AddCardsType.Normal => 0.05f, 
			AddCardsType.OneByOne => 0.25f, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Vector3? vector = _playBoard.FindActionSourceWorldPosition(action.Source);
		List<Card> list = Enumerable.Reverse(action.Args.Cards).ToList();
		List<CardWidget> cwList = new List<CardWidget>();
		Vector3 startPosition = DrawLocalPosition;
		Sequence s = DOTween.Sequence();
		AudioManager.PlayUi("CardAppear");
		int count = list.Count;
		float num = 600f;
		int num2 = Math.Min(10, count);
		if (count > 5)
		{
			num = 2400f / (float)num2;
		}
		for (int i = 0; i < num2; i++)
		{
			Card card = list[i];
			CardWidget cardWidget = CreateCardWidget(card, cardEffectLayer);
			cwList.Add(cardWidget);
			Transform transform = cardWidget.transform;
			if (vector.HasValue)
			{
				Vector3 valueOrDefault = vector.GetValueOrDefault();
				transform.position = valueOrDefault;
			}
			else
			{
				transform.localPosition = startPosition;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = interval * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(num * ((float)i - (float)(num2 - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		RefreshAll();
		CheckKickerPrefer(action.Args.Cards);
		switch (action.PresentationType)
		{
		case AddCardsType.Normal:
			StartCoroutine(EndRunner());
			break;
		case AddCardsType.OneByOne:
			yield return EndRunner();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		IEnumerator EndRunner()
		{
			AudioManager.PlayUi("CardFly");
			Sequence sequence = DOTween.Sequence();
			List<Transform> parents = new List<Transform>();
			foreach (var item3 in cwList.WithIndices())
			{
				int item = item3.index;
				CardWidget item2 = item3.elem;
				float atPosition2 = interval * (float)item;
				Transform transform2 = item2.transform;
				Transform transform3 = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
				parents.Add(transform3);
				transform3.localPosition = transform2.localPosition;
				transform2.SetParent(transform3);
				GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, transform3);
				sequence.Insert(atPosition2, transform3.DOLocalMove(startPosition, 0.4f).SetEase(Ease.InSine));
				sequence.Insert(atPosition2, transform2.DOLocalRotate(new Vector3(0f, 0f, 500f), 0.2f, RotateMode.FastBeyond360));
				sequence.Insert(atPosition2, transform2.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
				int num3 = UnityEngine.Random.Range(200, 400);
				sequence.Insert(atPosition2, transform2.DOLocalMoveY(num3, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
				sequence.Insert(atPosition2, gameObject.transform.DOLocalMoveY(num3, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
			}
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			foreach (CardWidget item4 in cwList)
			{
				UnityEngine.Object.Destroy(item4.gameObject);
			}
			ImageBlink(drawButton.image);
			RefreshDrawCount();
			foreach (Transform item5 in parents)
			{
				UnityEngine.Object.Destroy(item5.gameObject, 0.2f);
			}
		}
	}

	private IEnumerator ViewAddCardsToDiscard(AddCardsToDiscardAction action)
	{
		float interval = action.PresentationType switch
		{
			AddCardsType.Normal => 0.05f, 
			AddCardsType.OneByOne => 0.25f, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Vector3? vector = _playBoard.FindActionSourceWorldPosition(action.Source);
		List<Card> list = action.Args.Cards.ToList();
		List<CardWidget> list2 = new List<CardWidget>();
		Vector3 drawLocalPosition = DrawLocalPosition;
		Vector3 endPosition = DiscardLocalPosition;
		Sequence s = DOTween.Sequence();
		int count = list.Count;
		float num = 600f;
		int num2 = Math.Min(10, count);
		if (count > 5)
		{
			num = 2400f / (float)num2;
		}
		AudioManager.PlayUi("CardAppear");
		for (int i = 0; i < num2; i++)
		{
			Card card = list[i];
			CardWidget cardWidget = CreateCardWidget(card, cardEffectLayer);
			list2.Add(cardWidget);
			Transform transform = cardWidget.transform;
			if (vector.HasValue)
			{
				Vector3 valueOrDefault = vector.GetValueOrDefault();
				transform.position = valueOrDefault;
			}
			else
			{
				transform.localPosition = drawLocalPosition;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = interval * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(num * ((float)i - (float)(num2 - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		RefreshAll();
		CheckKickerPrefer(action.Args.Cards);
		switch (action.PresentationType)
		{
		case AddCardsType.Normal:
			StartCoroutine(EndRunner());
			break;
		case AddCardsType.OneByOne:
			yield return EndRunner();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		IEnumerator EndRunner()
		{
			AudioManager.PlayUi("CardFly");
			Sequence sequence = DOTween.Sequence();
			List<Transform> parents = new List<Transform>();
			foreach (var item3 in list2.WithIndices())
			{
				int item = item3.index;
				CardWidget item2 = item3.elem;
				float atPosition2 = interval * (float)item;
				Transform transform2 = item2.transform;
				Transform transform3 = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
				parents.Add(transform3);
				transform3.localPosition = transform2.localPosition;
				transform2.SetParent(transform3);
				GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, transform3);
				sequence.Insert(atPosition2, transform3.DOLocalMove(endPosition, 0.4f).SetEase(Ease.InSine));
				sequence.Insert(atPosition2, transform2.DOLocalRotate(new Vector3(0f, 0f, -500f), 0.2f, RotateMode.FastBeyond360));
				sequence.Insert(atPosition2, transform2.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
				int num3 = UnityEngine.Random.Range(200, 400);
				sequence.Insert(atPosition2, transform2.DOLocalMoveY(num3, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
				sequence.Insert(atPosition2, gameObject.transform.DOLocalMoveY(num3, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
			}
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			foreach (CardWidget item4 in list2)
			{
				UnityEngine.Object.Destroy(item4.gameObject);
			}
			ImageBlink(discardButton.image);
			RefreshDiscardCount();
			foreach (Transform item5 in parents)
			{
				UnityEngine.Object.Destroy(item5.gameObject, 0.2f);
			}
		}
	}

	private IEnumerator ViewAddCardsToDeck(AddCardsToDeckAction action)
	{
		Vector3? vector = _playBoard.FindActionSourceWorldPosition(action.Source);
		List<Card> cards = action.Args.Cards.ToList();
		List<CardWidget> list = new List<CardWidget>();
		Sequence s = DOTween.Sequence();
		float num = 0.05f;
		int count = cards.Count;
		float num2 = 600f;
		int num3 = Math.Min(10, count);
		if (count > 5)
		{
			num2 = 2400f / (float)num3;
		}
		AudioManager.PlayUi("CardAppear");
		for (int i = 0; i < num3; i++)
		{
			Card card = cards[i];
			CardWidget cardWidget = CreateCardWidget(card, cardEffectLayer);
			list.Add(cardWidget);
			Transform transform = cardWidget.transform;
			if (vector.HasValue)
			{
				Vector3 valueOrDefault = vector.GetValueOrDefault();
				transform.position = valueOrDefault;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = num * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(num2 * ((float)i - (float)(num3 - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		RefreshAll();
		CheckKickerPrefer(action.Args.Cards);
		UiManager.GetPanel<GameRunVisualPanel>().PlayAddToDeckEffect(cards, list);
	}

	private IEnumerator ViewAddCardsToExile(AddCardsToExileAction action)
	{
		float interval = action.PresentationType switch
		{
			AddCardsType.Normal => 0.05f, 
			AddCardsType.OneByOne => 0.25f, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		Vector3? vector = _playBoard.FindActionSourceWorldPosition(action.Source);
		List<Card> list = action.Args.Cards.ToList();
		List<CardWidget> list2 = new List<CardWidget>();
		Vector3 drawLocalPosition = DrawLocalPosition;
		_ = DiscardLocalPosition;
		Sequence s = DOTween.Sequence();
		int count = list.Count;
		float num = 600f;
		int num2 = Math.Min(10, count);
		if (count > 5)
		{
			num = 2400f / (float)num2;
		}
		AudioManager.PlayUi("CardAppear");
		for (int i = 0; i < num2; i++)
		{
			Card card = list[i];
			CardWidget cardWidget = CreateCardWidget(card, cardEffectLayer);
			list2.Add(cardWidget);
			Transform transform = cardWidget.transform;
			if (vector.HasValue)
			{
				Vector3 valueOrDefault = vector.GetValueOrDefault();
				transform.position = valueOrDefault;
			}
			else
			{
				transform.localPosition = drawLocalPosition;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = interval * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(num * ((float)i - (float)(num2 - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		RefreshAll();
		Sequence sequence = DOTween.Sequence();
		foreach (CardWidget widget in list2)
		{
			sequence.AppendCallback(() =>
			{
				widget.Exile();
			}).AppendInterval(interval);
		}
		sequence.SetUpdate(isIndependentUpdate: true);
		RefreshAll();
		RefreshAllZoneCount();
		CheckKickerPrefer(action.Args.Cards);
	}

	private IEnumerator ViewMoveCardToDrawZone(MoveCardToDrawZoneAction action)
	{
		CardTransitionType transitionType = action.TransitionType;
		if (transitionType == CardTransitionType.Normal || transitionType == CardTransitionType.SpecialBegin)
		{
			switch (action.Args.SourceZone)
			{
			case CardZone.None:
				throw new InvalidOperationException($"Trying to move card from invalid source zone {action.Args.SourceZone}.");
			case CardZone.Hand:
			case CardZone.PlayArea:
				yield return MoveCardToDrawZone(ExtractHandWidget(action.Args.Card));
				break;
			case CardZone.FollowArea:
				yield return MoveCardToDrawZone(FindFollowPlayWidget(action.Args.Card));
				break;
			case CardZone.Discard:
				RefreshDiscardCount();
				yield return SimpleCardFlyEffect(CardZone.Discard, CardZone.Draw);
				RefreshDrawCount();
				break;
			case CardZone.Exile:
				RefreshExileCount();
				yield return SimpleCardFlyEffect(CardZone.Exile, CardZone.Draw);
				RefreshDrawCount();
				break;
			default:
				throw new InvalidOperationException("Trying to move card from invalid source zone.");
			case CardZone.Draw:
				break;
			}
			RefreshAll();
		}
	}

	private IEnumerator ViewMoveCard(MoveCardAction action)
	{
		CardMovingEventArgs args = action.Args;
		if (args.DestinationZone == CardZone.Hand && args.SourceZone == CardZone.PlayArea)
		{
			CardReturnToHand(args.Card);
		}
		else
		{
			CardZone sourceZone = args.SourceZone;
			if (sourceZone == CardZone.Hand || sourceZone == CardZone.PlayArea)
			{
				CardTransitionType transitionType = action.TransitionType;
				switch (transitionType)
				{
				case CardTransitionType.Normal:
				{
					HandCard handCard = ExtractHandWidget(args.Card);
					if (handCard == null)
					{
						Debug.LogError("[CardUi] Cannot find hand widget for " + args.Card.DebugName);
						yield break;
					}
					_playBoard.CancelTargetSelectingIfCardIs(handCard);
					if (args.DestinationZone == CardZone.Discard)
					{
						yield return MoveCardToDiscard(handCard, args.Cause != ActionCause.TurnEnd);
					}
					else
					{
						FastRemoveHand(handCard);
					}
					break;
				}
				case CardTransitionType.SpecialBegin:
				{
					HandCard handCard2 = ExtractHandWidget(args.Card);
					if (handCard2 == null)
					{
						Debug.LogError("[CardUi] Cannot find hand widget for " + args.Card.DebugName);
						yield break;
					}
					_specialReactingWidgets.Add(handCard2);
					handCard2.SpecialReacting = true;
					break;
				}
				case CardTransitionType.SpecialEnd:
				{
					HandCard hand = _specialReactingWidgets.FirstOrDefault((HandCard w) => w.Card == args.Card);
					if (hand == null)
					{
						Debug.LogError("[CardUi] Cannot find moving widget for " + args.Card.DebugName);
						yield break;
					}
					yield return new WaitForSecondsRealtime(0.3f);
					_specialReactingWidgets.Remove(hand);
					hand.SpecialReacting = false;
					if (args.DestinationZone == CardZone.Discard)
					{
						yield return MoveCardToDiscard(hand, args.Cause != ActionCause.TurnEnd);
					}
					else
					{
						FastRemoveHand(hand);
					}
					break;
				}
				default:
					Debug.LogError(string.Format("[{0}] Cannot recognize transition type of {1}: {2}", "CardUi", "DrawCardAction", transitionType));
					break;
				}
			}
			else if (args.SourceZone == CardZone.FollowArea)
			{
				CardWidget cardWidget = FindFollowPlayWidget(args.Card);
				if (args.DestinationZone == CardZone.Discard)
				{
					_followPlayWidgets.Remove(cardWidget);
					yield return MoveCardToDiscard(cardWidget);
				}
				else if (args.DestinationZone == CardZone.Hand)
				{
					_followPlayWidgets.Remove(cardWidget);
					HandCard item = ConvertToHand(cardWidget);
					_handWidgets.Add(item);
					AdjustCardsPosition();
					RefreshAllCardsEdge();
				}
				else
				{
					FastRemoveCard(cardWidget);
				}
			}
			else if (args.DestinationZone == CardZone.Hand)
			{
				CardTransitionType transitionType2 = action.TransitionType;
				if (transitionType2 == CardTransitionType.Normal || transitionType2 == CardTransitionType.SpecialBegin)
				{
					HandCard handCard3 = CreateHandWidget(args.Card);
					Vector3 position = args.SourceZone switch
					{
						CardZone.Draw => DrawPosition, 
						CardZone.Discard => DiscardPosition, 
						CardZone.Exile => ExilePosition, 
						_ => throw new ArgumentOutOfRangeException($"[CardUi] Cannot view card move from {args.SourceZone} to {args.DestinationZone}"), 
					};
					Transform transform = handCard3.transform;
					transform.position = position;
					transform.localScale = Vector3.zero;
					_handWidgets.Add(handCard3);
					AdjustCardsPosition();
					RefreshAllCardsEdge();
				}
			}
			else if (action.DreamCardsAction != null)
			{
				yield return ShowCardMoveRunner(args.Card, action.DreamCardsAction.Cards.IndexOf(args.Card), action.DreamCardsAction.Cards.Count);
			}
			else
			{
				yield return SimpleCardFlyEffect(args.SourceZone, args.DestinationZone);
			}
		}
		RefreshAll();
		RefreshAllZoneCount();
	}

	private IEnumerator ViewUpgradeCard(UpgradeCardAction action)
	{
		Card card = action.Card;
		bool flag = false;
		Vector3 vector = Vector3.zero;
		Vector3 stopPosition = Vector3.zero;
		switch (card.Zone)
		{
		case CardZone.Hand:
		{
			HandCard handCard = FindHandWidget(card);
			if (handCard != null)
			{
				GameObject obj = UnityEngine.Object.Instantiate(cardUpgrade, handCard.transform);
				AudioManager.PlayUi("UpgradeCardTemp");
				UnityEngine.Object.Destroy(obj, 2f);
			}
			break;
		}
		case CardZone.Draw:
			flag = true;
			vector = DrawLocalPosition;
			stopPosition = vector + _rightOffset;
			break;
		case CardZone.Discard:
			flag = true;
			vector = DiscardLocalPosition;
			stopPosition = vector + _leftOffset;
			break;
		case CardZone.Exile:
			flag = true;
			vector = ExileLocalPosition;
			stopPosition = vector + _leftOffset;
			break;
		}
		if (flag)
		{
			ViewCard(card, vector, stopPosition, playUpgradeEffect: true);
		}
		yield return new WaitForSecondsRealtime(0.5f);
		RefreshAll();
	}

	private IEnumerator ViewUpgradeCards(UpgradeCardsAction action)
	{
		List<Card> list = new List<Card>();
		List<Card> list2 = new List<Card>();
		List<Card> list3 = new List<Card>();
		Card[] cards = action.Cards;
		foreach (Card card in cards)
		{
			switch (card.Zone)
			{
			case CardZone.Hand:
			{
				HandCard handCard = FindHandWidget(card);
				if (handCard != null)
				{
					GameObject obj = UnityEngine.Object.Instantiate(cardUpgrade, handCard.transform);
					AudioManager.PlayUi("UpgradeCardTemp");
					UnityEngine.Object.Destroy(obj, 2f);
				}
				break;
			}
			case CardZone.Draw:
				if (list.Count < 5)
				{
					list.Add(card);
				}
				break;
			case CardZone.Discard:
				if (list2.Count < 5)
				{
					list2.Add(card);
				}
				break;
			case CardZone.Exile:
				if (list3.Count < 5)
				{
					list3.Add(card);
				}
				break;
			}
		}
		if (list.Count > 0)
		{
			foreach (var (num, card2) in list.WithIndices())
			{
				ViewCard(card2, DrawLocalPosition, DrawLocalPosition + _rightOffset + num * new Vector3(100f, 0f, 0f), playUpgradeEffect: true);
			}
		}
		if (list2.Count > 0)
		{
			foreach (var (num2, card3) in list2.WithIndices())
			{
				ViewCard(card3, DiscardLocalPosition, DiscardLocalPosition + _leftOffset + num2 * new Vector3(-100f, 0f, 0f), playUpgradeEffect: true);
			}
		}
		if (list3.Count > 0)
		{
			foreach (var (num3, card4) in list3.WithIndices())
			{
				ViewCard(card4, ExileLocalPosition, ExileLocalPosition + _leftOffset + num3 * new Vector3(-100f, 0f, 0f), playUpgradeEffect: true);
			}
		}
		yield return new WaitForSecondsRealtime(0.5f);
		RefreshAll();
	}

	public void ConfirmUseCard(HandCard hand)
	{
		hand.PendingUse = true;
		_pendingUseWidgets.Add(hand);
		AdjustPendingCardsLocation();
		AdjustCardsPosition();
	}

	private void AdjustPendingCardsLocation()
	{
		if (_pendingUseWidgets.Count <= 0)
		{
			return;
		}
		foreach (HandCard pendingUseWidget in _pendingUseWidgets)
		{
			pendingUseWidget.transform.SetParent(transform);
		}
		for (int num = _pendingUseWidgets.Count - 1; num >= 0; num--)
		{
			_pendingUseWidgets[num].transform.SetParent(cardPendingUseCache);
		}
		float num2 = 50f;
		if (_pendingUseWidgets.Count > 1)
		{
			num2 = Mathf.Min(50f, 200f / (float)(_pendingUseWidgets.Count - 1));
		}
		for (int i = 0; i < _pendingUseWidgets.Count; i++)
		{
			_pendingUseWidgets[i].PendingUsePosition = cardPendingUsePoint.localPosition + new Vector3((0f - num2) * (float)i, 0f);
		}
	}

	private void AdjustCardsPosition(bool reOrder = false)
	{
		float num = _rectTransform.rect.width / curvatureRatio;
		if (reOrder)
		{
			ReOrderHands();
		}
		List<HandCard> list = GetUnpendingHands().ToList();
		float num2 = (float)list.Count / 2f - 0.5f;
		float num3 = deltaX;
		int count = list.Count;
		if (count < 12)
		{
			if (count == 11)
			{
				num3 *= 0.91f;
			}
		}
		else
		{
			num3 *= 0.84f;
		}
		for (int i = 0; i < list.Count; i++)
		{
			float num4 = (float)i - num2;
			HandCard handCard = list[i];
			float num5 = num4 * num3;
			float y = (float.IsInfinity(num) ? 0f : ((num.Square() - num5.Square()).Sqrt() - num));
			CardBaseV2List[i] = new Vector2(num5, y) + handOffset;
			CardBaseRotateList[i] = (0f - deltaRotate) * num4;
			handCard.NormalPosition = CardBaseV2List[i];
			handCard.NormalRotation = Quaternion.Euler(0f, 0f, CardBaseRotateList[i]);
			CardBaseV2List[i] += HalfScreenV2;
			handCard.HoveredPosition = new Vector3(num5, hoveredY) + new Vector3(handOffset.x, handOffset.y);
			handCard.HoveredRotation = Quaternion.identity;
		}
	}

	private void ReOrderHands()
	{
		_handWidgets = _handWidgets.OrderBy((HandCard hand) => Battle.HandZone.IndexOf(hand.Card)).ToList();
		foreach (HandCard handWidget in _handWidgets)
		{
			handWidget.MoveToParentWhenReordering(cardHandReorderCache);
			handWidget.MoveToParentWhenReordering(cardHandParent);
		}
	}

	private void DelayedAdjustCardsPosition(float delay = 0.4f)
	{
		float num = Time.unscaledTime + delay;
		float? nextAdjustCardTime = _nextAdjustCardTime;
		float value;
		if (nextAdjustCardTime.HasValue)
		{
			float valueOrDefault = nextAdjustCardTime.GetValueOrDefault();
			value = Mathf.Max(valueOrDefault, num);
		}
		else
		{
			value = num;
		}
		_nextAdjustCardTime = value;
	}

	public void RefreshAll()
	{
		foreach (var item3 in _handWidgets.WithIndices())
		{
			int item = item3.index;
			HandCard item2 = item3.elem;
			item2.HandIndex = item;
			item2.RefreshStatus();
		}
		RefreshAllCardsEdge();
	}

	public void RefreshAllCardsEdge()
	{
		bool endTurnParticle = true;
		foreach (HandCard handWidget in _handWidgets)
		{
			bool canUse = _playBoard.UseCardVerify(handWidget.Card, showErrorChat: false, out var kickerUsable);
			handWidget.SetUsableStatus(canUse, kickerUsable);
			if (handWidget.CardWidget.Edge != CardWidget.EdgeStatus.None)
			{
				endTurnParticle = false;
			}
		}
		_playBoard.SetEndTurnParticle(endTurnParticle);
	}

	public void StartCardsEndNotify()
	{
		foreach (HandCard handWidget in _handWidgets)
		{
			if (handWidget.CanUse)
			{
				handWidget.CardWidget.SetEndingNotify();
			}
		}
	}

	private void RefreshDrawCount()
	{
		DrawCount = Battle.DrawZone.Count;
		if (Battle.DrawZone.Any((Card card) => card.IsFollowCard))
		{
			DrawUpperCount = Battle.DrawZone.Count((Card card) => card.IsFollowCard);
			drawUpperText.color = _followColor;
		}
		else if (Battle.DrawZone.Any((Card card) => card.IsDreamCard))
		{
			DrawUpperCount = Battle.DrawZone.Count((Card card) => card.IsDreamCard);
			drawUpperText.color = _dreamColor;
		}
		else
		{
			DrawUpperCount = 0;
		}
		drawUpperRoot.Active(DrawUpperCount > 0);
		if (DrawUpperCount <= 0)
		{
			HideDrawFastView();
		}
	}

	private void RefreshDiscardCount()
	{
		DiscardCount = Battle.DiscardZone.Count;
		DiscardUpperCount = Battle.DiscardZone.Count((Card card) => card.IsDreamCard);
		discardUpperRoot.Active(DiscardUpperCount > 0);
		if (DiscardUpperCount <= 0)
		{
			HideDiscardFastView();
		}
	}

	private void RefreshExileCount()
	{
		ExileCount = Battle.ExileZone.Count;
	}

	private void RefreshAllZoneCount()
	{
		RefreshDrawCount();
		RefreshDiscardCount();
		RefreshExileCount();
	}

	private static void ImageBlink(Component image)
	{
		Transform trans = image.transform;
		trans.DOKill();
		trans.DOScale(new Vector3(1.2f, 1.2f, 1f), 0.05f).From(Vector3.one).OnComplete(() =>
		{
			trans.DOScale(Vector3.one, 0.05f);
		})
			.SetUpdate(isIndependentUpdate: true)
			.SetAutoKill(autoKillOnCompletion: true);
	}

	public void ShowDrawFastView()
	{
		if (Battle.DrawZone.Any((Card card) => card.IsFollowCard))
		{
			fastDrawViewer.Show(Battle.DrawZoneIndexOrder.Where((Card card) => card.IsFollowCard).ToList());
		}
		else if (Battle.DrawZone.Any((Card card) => card.IsDreamCard))
		{
			fastDrawViewer.Show(Battle.DrawZoneIndexOrder.Where((Card card) => card.IsDreamCard).ToList());
		}
	}

	public void ShowDiscardFastView()
	{
		if (Battle.DiscardZone.Any((Card card) => card.IsDreamCard))
		{
			fastDiscardViewer.Show(Battle.DiscardZone.Where((Card card) => card.IsDreamCard).ToList());
		}
	}

	public void HideDrawFastView()
	{
		fastDrawViewer.Hide();
	}

	public void HideDiscardFastView()
	{
		fastDiscardViewer.Hide();
	}

	private void HideFastViewers()
	{
		HideDrawFastView();
		HideDiscardFastView();
	}

	public IEnumerator ViewCardFromZone(Card card, CardZone zone)
	{
		Vector3 vector = zone switch
		{
			CardZone.Draw => DrawLocalPosition, 
			CardZone.Discard => DiscardLocalPosition, 
			CardZone.Exile => ExileLocalPosition, 
			_ => throw new ArgumentOutOfRangeException("zone", zone, $"Cannot view cards from zone {zone}"), 
		};
		Vector3 endValue = zone switch
		{
			CardZone.Draw => vector + _rightOffset, 
			CardZone.Discard => vector + _leftOffset, 
			CardZone.Exile => vector + _leftOffset, 
			_ => throw new ArgumentOutOfRangeException("zone", zone, $"Cannot view cards from zone {zone}"), 
		};
		CardWidget widget = CreateCardWidget(card);
		_viewWidget.Add(widget);
		Transform transform = widget.transform;
		transform.SetParent(base.transform);
		transform.localPosition = vector;
		widget.Card = card;
		CanvasGroup canvasGroup = widget.CanvasGroup;
		canvasGroup.interactable = false;
		DOTween.Sequence().Join(transform.DOScale(1f, 0.1f).From(0f)).Join(transform.DOLocalMove(endValue, 0.1f).SetEase(Ease.OutCubic))
			.Insert(0.8f, canvasGroup.DOFade(0f, 0.1f).SetLink(widget.gameObject))
			.Insert(0.8f, transform.DOLocalMoveX(50f, 0.1f).SetRelative(isRelative: true).SetEase(Ease.OutCubic))
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(widget.gameObject)
			.OnComplete(() =>
			{
				_viewWidget.Remove(widget);
				UnityEngine.Object.Destroy(widget.gameObject);
			});
		yield return new WaitForSecondsRealtime(0.5f);
	}

	private void ViewCard(Card card, Vector3 startPosition, Vector3 stopPosition, bool playUpgradeEffect)
	{
		CardWidget widget = CreateCardWidget(card);
		_viewWidget.Add(widget);
		Transform transform = widget.transform;
		transform.SetParent(base.transform);
		transform.localPosition = startPosition;
		widget.Card = card;
		CanvasGroup canvasGroup = widget.CanvasGroup;
		canvasGroup.interactable = false;
		if (playUpgradeEffect)
		{
			GameObject obj = UnityEngine.Object.Instantiate(cardUpgrade, transform);
			AudioManager.PlayUi("UpgradeCardTemp");
			UnityEngine.Object.Destroy(obj, 2f);
		}
		DOTween.Sequence().Join(transform.DOScale(1f, 0.1f).From(0f)).Join(transform.DOLocalMove(stopPosition, 0.1f).SetEase(Ease.OutCubic))
			.Insert(0.8f, canvasGroup.DOFade(0f, 0.1f).SetLink(widget.gameObject))
			.Insert(0.8f, transform.DOLocalMoveX(50f, 0.1f).SetRelative(isRelative: true).SetEase(Ease.OutCubic))
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(widget.gameObject)
			.OnComplete(() =>
			{
				_viewWidget.Remove(widget);
				UnityEngine.Object.Destroy(widget.gameObject);
			});
	}

	private IEnumerator ViewPlayCard(PlayCardAction action)
	{
		Card card = action.Args.Card;
		float duration = 0.1f;
		RefreshAllZoneCount();
		HandCard handCard = ExtractHandWidget(card);
		CardWidget cardWidget = ((handCard != null) ? handCard.CardWidget : CreateCardWidget(card));
		_followPlayWidgets.Add(cardWidget);
		Transform transform = cardWidget.transform;
		transform.SetParent(base.transform);
		if (card.IsPlayTwiceToken)
		{
			transform.localPosition = cardPendingUsePoint.localPosition;
			if (card.PlayTwiceSourceCard != null)
			{
				HandCard handCard2 = _handWidgets.FirstOrDefault((HandCard hand) => hand.Card == card.PlayTwiceSourceCard);
				if (handCard2 != null)
				{
					transform.localPosition = handCard2.transform.localPosition;
				}
			}
		}
		else if (handCard == null)
		{
			switch (action.SourceZone)
			{
			case CardZone.Discard:
				transform.localPosition = DiscardLocalPosition;
				duration = 0.2f;
				break;
			case CardZone.Exile:
				transform.localPosition = ExileLocalPosition;
				duration = 0.2f;
				break;
			default:
				transform.localPosition = DrawLocalPosition;
				break;
			}
		}
		cardWidget.Card = card;
		cardWidget.CanvasGroup.interactable = false;
		if (handCard != null)
		{
			transform.localRotation = Quaternion.identity;
		}
		DOTween.Sequence().Join(transform.DOScale(1f, duration).From(0f)).Join(transform.DOLocalMove(cardFollowPlayPoint.localPosition + PlayCardOffset, duration))
			.SetEase(Ease.OutCubic)
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(cardWidget.gameObject);
		yield return new WaitForSecondsRealtime(0.3f);
	}

	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		_playBoard = GetComponentInParent<PlayBoard>();
		drawButton.onClick.AddListener(_playBoard.ShowDrawZone);
		SimpleTooltipSource.CreateWithTooltipKeyAndArgs(drawButton.gameObject, "DrawZone", 5).WithPosition(TooltipDirection.Top, TooltipAlignment.Min);
		discardButton.onClick.AddListener(_playBoard.ShowDiscardZone);
		SimpleTooltipSource.CreateWithTooltipKey(discardButton.gameObject, "DiscardZone").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		exileButton.onClick.AddListener(_playBoard.ShowExileZone);
		SimpleTooltipSource.CreateWithTooltipKey(exileButton.gameObject, "ExileZone").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		for (int i = 0; i < 12; i++)
		{
			CardBaseV2List.Add(Vector2.zero);
			CardBaseRotateList.Add(0f);
		}
	}

	private void Update()
	{
		float? nextAdjustCardTime = _nextAdjustCardTime;
		if (nextAdjustCardTime.HasValue)
		{
			float valueOrDefault = nextAdjustCardTime.GetValueOrDefault();
			if (Time.unscaledTime > valueOrDefault)
			{
				AdjustCardsPosition();
				_nextAdjustCardTime = null;
			}
		}
	}

	public void EnterBattle(BattleController battle)
	{
		Battle = battle;
		RefreshAllZoneCount();
		foreach (Card item in battle.HandZone)
		{
			_handWidgets.Add(CreateHandWidget(item));
		}
		battle.ActionViewer.Register<DrawCardAction>(ViewDrawCard);
		battle.ActionViewer.Register<DrawSelectedCardAction>(ViewDrawSelectedCard);
		battle.ActionViewer.Register<DiscardAction>(ViewDiscard);
		battle.ActionViewer.Register<ExileCardAction>(ViewExileCard);
		battle.ActionViewer.Register<RemoveCardAction>(ViewRemoveCard);
		battle.ActionViewer.Register<TransformCardAction>(ViewTransformCard);
		battle.ActionViewer.Register<RetainAction>(ViewRetain);
		battle.ActionViewer.Register<ReshuffleAction>(ViewReshuffle);
		battle.ActionViewer.Register<AddCardsToHandAction>(ViewAddCardsToHand);
		battle.ActionViewer.Register<AddCardsToDrawZoneAction>(ViewAddCardsToDrawZone);
		battle.ActionViewer.Register<AddCardsToDiscardAction>(ViewAddCardsToDiscard);
		battle.ActionViewer.Register<AddCardsToDeckAction>(ViewAddCardsToDeck);
		battle.ActionViewer.Register<AddCardsToExileAction>(ViewAddCardsToExile);
		battle.ActionViewer.Register<MoveCardToDrawZoneAction>(ViewMoveCardToDrawZone);
		battle.ActionViewer.Register<MoveCardAction>(ViewMoveCard);
		battle.ActionViewer.Register<UpgradeCardAction>(ViewUpgradeCard);
		battle.ActionViewer.Register<UpgradeCardsAction>(ViewUpgradeCards);
		battle.ActionViewer.Register<PlayCardAction>(ViewPlayCard);
		battle.CardUsingCanceled.AddHandler(OnCardUsingCanceled, GameEventPriority.Lowest);
	}

	private void OnCardUsingCanceled(CardUsingEventArgs args)
	{
		CancelUse(args.Card);
		UiManager.GetPanel<BattleManaPanel>().RefundFront();
	}

	public void LeaveBattle(BattleController battle)
	{
		battle.ActionViewer.Unregister<DrawCardAction>(ViewDrawCard);
		battle.ActionViewer.Unregister<DrawSelectedCardAction>(ViewDrawSelectedCard);
		battle.ActionViewer.Unregister<DiscardAction>(ViewDiscard);
		battle.ActionViewer.Unregister<ExileCardAction>(ViewExileCard);
		battle.ActionViewer.Unregister<RemoveCardAction>(ViewRemoveCard);
		battle.ActionViewer.Unregister<TransformCardAction>(ViewTransformCard);
		battle.ActionViewer.Unregister<RetainAction>(ViewRetain);
		battle.ActionViewer.Unregister<ReshuffleAction>(ViewReshuffle);
		battle.ActionViewer.Unregister<AddCardsToHandAction>(ViewAddCardsToHand);
		battle.ActionViewer.Unregister<AddCardsToDrawZoneAction>(ViewAddCardsToDrawZone);
		battle.ActionViewer.Unregister<AddCardsToDiscardAction>(ViewAddCardsToDiscard);
		battle.ActionViewer.Unregister<AddCardsToDeckAction>(ViewAddCardsToDeck);
		battle.ActionViewer.Unregister<AddCardsToExileAction>(ViewAddCardsToExile);
		battle.ActionViewer.Unregister<MoveCardToDrawZoneAction>(ViewMoveCardToDrawZone);
		battle.ActionViewer.Unregister<MoveCardAction>(ViewMoveCard);
		battle.ActionViewer.Unregister<UpgradeCardAction>(ViewUpgradeCard);
		battle.ActionViewer.Unregister<UpgradeCardsAction>(ViewUpgradeCards);
		battle.ActionViewer.Unregister<PlayCardAction>(ViewPlayCard);
		battle.CardUsingCanceled.RemoveHandler(OnCardUsingCanceled, GameEventPriority.Lowest);
		ClearAll();
		Battle = null;
	}

	private void ClearAll()
	{
		this.DOKill(complete: true);
		foreach (HandCard handWidget in _handWidgets)
		{
			UnityEngine.Object.Destroy(handWidget.gameObject);
		}
		_handWidgets.Clear();
		foreach (CardWidget followPlayWidget in _followPlayWidgets)
		{
			UnityEngine.Object.Destroy(followPlayWidget.gameObject);
		}
		_followPlayWidgets.Clear();
		foreach (CardWidget item in _viewWidget)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
		_viewWidget.Clear();
		foreach (Transform item2 in cardEffectLayer)
		{
			UnityEngine.Object.Destroy(item2.gameObject);
		}
		HideFastViewers();
	}

	private static void CheckKickerPrefer(IEnumerable<Card> cards)
	{
		UiManager.GetPanel<BattleManaPanel>().CheckKickerPrefer(cards);
	}
}
