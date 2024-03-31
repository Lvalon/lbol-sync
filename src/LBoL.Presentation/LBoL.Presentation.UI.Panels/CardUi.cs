using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Widgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class CardUi : MonoBehaviour
{
	private readonly WeakReference<BattleController> _battle = new WeakReference<BattleController>(null);

	private List<HandCard> _handWidgets = new List<HandCard>();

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

	private int _discardCount;

	private int _exileCount;

	[SerializeField]
	private Button drawZoneButton;

	[SerializeField]
	private TextMeshProUGUI drawZoneText;

	[SerializeField]
	private Button discardZoneButton;

	[SerializeField]
	private TextMeshProUGUI discardZoneText;

	[SerializeField]
	private Button exileZoneButton;

	[SerializeField]
	private TextMeshProUGUI exileZoneText;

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
	private GameObject pileTransformEffect;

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
			drawZoneText.text = value.ToString();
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
			discardZoneText.text = value.ToString();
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
			exileZoneText.text = value.ToString();
			if (value > 0)
			{
				exileZoneButton.gameObject.SetActive(value: true);
				exileZoneText.gameObject.SetActive(value: true);
			}
			else
			{
				exileZoneButton.gameObject.SetActive(value: false);
				exileZoneText.gameObject.SetActive(value: false);
			}
		}
	}

	public Vector3 DrawZonePos => drawZoneButton.transform.position;

	public Vector3 DiscardZonePos => discardZoneButton.transform.position;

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
		return handCard;
	}

	public HandCard FindHandWidget(Card card)
	{
		return _handWidgets.FirstOrDefault((HandCard hand) => hand.Card == card);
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

	public void CancelUse(Card card)
	{
		HandCard handCard = FindHandWidget(card);
		if (handCard != null)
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
		if (handCard != null)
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
		if (handCard != null)
		{
			handCard.Summon();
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
		DrawCount = Battle.DrawZone.Count;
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
		Button button = from switch
		{
			CardZone.Draw => drawZoneButton, 
			CardZone.Discard => discardZoneButton, 
			CardZone.Exile => exileZoneButton, 
			_ => throw new ArgumentOutOfRangeException("from", from, null), 
		};
		Button button2 = to switch
		{
			CardZone.Draw => drawZoneButton, 
			CardZone.Discard => discardZoneButton, 
			CardZone.Exile => exileZoneButton, 
			_ => throw new ArgumentOutOfRangeException("from", from, null), 
		};
		Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
		parent.localPosition = button.transform.localPosition;
		CardFlyBrief clone = UnityEngine.Object.Instantiate(cardFlyBrief, parent);
		parent.DOLocalMove(button2.transform.localPosition, time).SetEase(Ease.InSine).SetLink(parent.gameObject)
			.OnComplete(() =>
			{
				clone.CloseCard();
				UnityEngine.Object.Destroy(parent.gameObject, 0.5f);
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
				if (handCard != null)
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
				if (handCard2 != null)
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
			if (handCard3 != null)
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
		if (hand != null)
		{
			_playBoard.CancelTargetSelectingIfCardIs(hand);
			StartCoroutine(PlayDiscardEffect());
			AdjustCardsPosition();
			RefreshAllCardsEdge();
			yield return new WaitForSecondsRealtime(0.05f);
		}
		RefreshAll();
		DrawCount = Battle.DrawZone.Count;
		IEnumerator PlayDiscardEffect()
		{
			hand.IsDisappearing = true;
			Transform transform = hand.transform;
			Transform parent = UnityEngine.Object.Instantiate(cardFlyHelperPrefab, cardEffectLayer);
			parent.localPosition = transform.localPosition;
			transform.SetParent(parent);
			GameObject gameObject = UnityEngine.Object.Instantiate(cardFlyTrail, parent);
			Sequence sequence = DOTween.Sequence();
			sequence.Join(parent.DOLocalMove(drawZoneButton.transform.localPosition, 0.4f).SetEase(Ease.InSine));
			sequence.Join(transform.DOLocalRotate(new Vector3(0f, 0f, 460f), 0.2f, RotateMode.FastBeyond360));
			sequence.Join(transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
			int num = UnityEngine.Random.Range(100, 300);
			sequence.Join(transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			sequence.Join(gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			ImageBlink(drawZoneButton.image);
			UnityEngine.Object.Destroy(hand.gameObject);
			UnityEngine.Object.Destroy(parent.gameObject, 0.2f);
		}
	}

	private IEnumerator MoveCardToDiscard(HandCard hand, bool adjustCardsPosition)
	{
		if (hand != null)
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
		DiscardCount = Battle.DiscardZone.Count;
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
			sequence.Join(parent.DOLocalMove(discardZoneButton.transform.localPosition, 0.4f).SetEase(Ease.InSine));
			sequence.Join(transform.DOLocalRotate(new Vector3(0f, 0f, hand.PendingUse ? (-500) : (-460)), 0.2f, RotateMode.FastBeyond360));
			sequence.Join(transform.DOScale(new Vector3(0.2f, 0.2f, 1f), 0.2f));
			int num = (hand.PendingUse ? UnityEngine.Random.Range(100, 200) : UnityEngine.Random.Range(100, 300));
			sequence.Join(transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			sequence.Join(gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
				.SetLoops(2, LoopType.Yoyo));
			yield return sequence.SetUpdate(isIndependentUpdate: true).SetAutoKill(autoKillOnCompletion: true).SetTarget(this)
				.WaitForCompletion();
			ImageBlink(discardZoneButton.image);
			UnityEngine.Object.Destroy(hand.gameObject);
			UnityEngine.Object.Destroy(parent.gameObject, 0.5f);
		}
	}

	private IEnumerator ViewExileCard(ExileCardAction action)
	{
		Card card = action.Args.Card;
		CardZone sourceZone = action.SourceZone;
		if (action.TransitionType == CardTransitionType.Normal)
		{
			if (sourceZone == CardZone.Hand || sourceZone == CardZone.PlayArea)
			{
				HandCard handCard = ExtractHandWidget(action.Args.Card);
				if (handCard != null)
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
			}
			else
			{
				Sequence s = DOTween.Sequence();
				HandCard cardWidget = CreateHandWidget(card);
				Transform transform = cardWidget.transform;
				transform.position = sourceZone switch
				{
					CardZone.Discard => discardZoneButton.transform.position, 
					CardZone.Draw => drawZoneButton.transform.position, 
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
			}
			RefreshAll();
			UpdateAllZoneCount();
		}
		else if (action.TransitionType == CardTransitionType.SpecialBegin)
		{
			if (sourceZone == CardZone.Hand || sourceZone == CardZone.PlayArea)
			{
				HandCard handCard2 = ExtractHandWidget(action.Args.Card);
				if (handCard2 != null)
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
			UpdateAllZoneCount();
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
				if (cardWidget != null)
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
		HandCard handCard = ExtractHandWidget(action.Args.Card);
		if (handCard != null)
		{
			_playBoard.CancelTargetSelectingIfCardIs(handCard);
			handCard.Remove();
			AdjustPendingCardsLocation();
			AdjustCardsPosition();
			RefreshAllCardsEdge();
			yield return new WaitForSecondsRealtime(0.1f);
		}
		RefreshAll();
		UpdateAllZoneCount();
	}

	private IEnumerator ViewTransformCard(TransformCardAction action)
	{
		switch (action.Args.DestinationCard.Zone)
		{
		case CardZone.Hand:
		{
			HandCard handCard = FindHandWidget(action.Args.SourceCard);
			if (handCard != null)
			{
				_playBoard.CancelTargetSelectingIfCardIs(handCard);
				handCard.CardWidget.Card = action.Args.DestinationCard;
				handCard.TransformEffect();
				AdjustPendingCardsLocation();
				AdjustCardsPosition();
				RefreshAllCardsEdge();
				yield return new WaitForSecondsRealtime(0.1f);
			}
			RefreshAll();
			UpdateAllZoneCount();
			break;
		}
		case CardZone.Draw:
		{
			GameObject gameObject2 = UnityEngine.Object.Instantiate(pileTransformEffect, drawZoneButton.transform);
			gameObject2.GetComponentInChildren<ParticleSystem>().Play(withChildren: true);
			UnityEngine.Object.Destroy(gameObject2, 3f);
			break;
		}
		case CardZone.Discard:
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(pileTransformEffect, discardZoneButton.transform);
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
				parent.localPosition = discardZoneButton.transform.localPosition;
				CardFlyBrief clone = UnityEngine.Object.Instantiate(cardFlyBrief, parent);
				Transform target = clone.transform;
				parent.DOLocalMove(drawZoneButton.transform.localPosition, 0.5f).SetEase(Ease.InSine).OnComplete(() =>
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
			DrawCount = Battle.DrawZone.Count;
			DiscardCount = Battle.DiscardZone.Count;
			ExileCount = Battle.ExileZone.Count;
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
		Vector3 localPosition = drawZoneButton.transform.localPosition;
		Vector3 endPosition = discardZoneButton.transform.localPosition;
		Sequence s = DOTween.Sequence();
		int count = list.Count;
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
				transform.localPosition = localPosition;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = interval * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(600f * ((float)i - (float)(count - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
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
				int num = UnityEngine.Random.Range(200, 400);
				sequence.Insert(atPosition2, transform2.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
				sequence.Insert(atPosition2, gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
			}
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			foreach (CardWidget item5 in list2)
			{
				UnityEngine.Object.Destroy(item5.gameObject);
			}
			ImageBlink(discardZoneButton.image);
			DiscardCount = Battle.DiscardZone.Count;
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
		Vector3 startPosition = drawZoneButton.transform.localPosition;
		Sequence s = DOTween.Sequence();
		AudioManager.PlayUi("CardAppear");
		int num = list.Count();
		if (num > 5)
		{
			Debug.LogWarning("Adding 5+ cards in one time, which may cause presentation weired.");
		}
		for (int i = 0; i < num; i++)
		{
			Card card = list[i];
			CardWidget cardWidget = CreateCardWidget(card, _rectTransform);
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
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(600f * ((float)i - (float)(num - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		RefreshAll();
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
				int num2 = UnityEngine.Random.Range(200, 400);
				sequence.Insert(atPosition2, transform2.DOLocalMoveY(num2, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
				sequence.Insert(atPosition2, gameObject.transform.DOLocalMoveY(num2, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
			}
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			foreach (CardWidget item4 in cwList)
			{
				UnityEngine.Object.Destroy(item4.gameObject);
			}
			ImageBlink(drawZoneButton.image);
			DrawCount = Battle.DrawZone.Count;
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
		Vector3 localPosition = drawZoneButton.transform.localPosition;
		Vector3 endPosition = discardZoneButton.transform.localPosition;
		Sequence s = DOTween.Sequence();
		int count = list.Count;
		if (count > 5)
		{
			Debug.LogWarning("Adding 5+ cards in one time, which may cause presentation weired.");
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
				transform.localPosition = localPosition;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = interval * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(600f * ((float)i - (float)(count - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		RefreshAll();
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
				int num = UnityEngine.Random.Range(200, 400);
				sequence.Insert(atPosition2, transform2.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
				sequence.Insert(atPosition2, gameObject.transform.DOLocalMoveY(num, 0.2f).SetEase(Ease.OutSine).SetRelative(isRelative: true)
					.SetLoops(2, LoopType.Yoyo));
			}
			yield return sequence.SetUpdate(isIndependentUpdate: true).WaitForCompletion();
			foreach (CardWidget item4 in list2)
			{
				UnityEngine.Object.Destroy(item4.gameObject);
			}
			ImageBlink(discardZoneButton.image);
			DiscardCount = Battle.DiscardZone.Count;
			foreach (Transform item5 in parents)
			{
				UnityEngine.Object.Destroy(item5.gameObject, 0.2f);
			}
		}
	}

	private IEnumerator ViewAddCardsToDeck(AddCardsToDeckAction action)
	{
		Vector3? vector = _playBoard.FindActionSourceWorldPosition(action.Source);
		Card[] cards = action.Args.Cards.ToArray();
		List<CardWidget> list = new List<CardWidget>();
		Sequence s = DOTween.Sequence();
		int num = cards.Length;
		if (num > 5)
		{
			Debug.LogWarning("Adding 5+ cards in one time, which may cause presentation weired.");
		}
		float num2 = 0.05f;
		AudioManager.PlayUi("CardAppear");
		for (int i = 0; i < num; i++)
		{
			Card card = cards[i];
			CardWidget cardWidget = CreateCardWidget(card, _rectTransform);
			list.Add(cardWidget);
			Transform transform = cardWidget.transform;
			if (vector.HasValue)
			{
				Vector3 valueOrDefault = vector.GetValueOrDefault();
				transform.position = valueOrDefault;
			}
			cardWidget.gameObject.SetActive(value: false);
			transform.localScale = new Vector3(0.2f, 0.2f);
			float atPosition = num2 * (float)i;
			s.InsertCallback(atPosition, () =>
			{
				cardWidget.gameObject.SetActive(value: true);
			});
			s.Insert(atPosition, transform.DOLocalMove(new Vector3(600f * ((float)i - (float)(num - 1) / 2f), 0f), 0.3f)).SetEase(Ease.OutSine);
			s.Insert(atPosition, transform.DOScale(Vector3.one, 0.3f));
		}
		yield return s.AppendInterval(0.3f).SetUpdate(isIndependentUpdate: true).WaitForCompletion();
		RefreshAll();
		UiManager.GetPanel<GameRunVisualPanel>().PlayAddToDeckEffect(cards, list);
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
			case CardZone.Discard:
				DiscardCount = Battle.DiscardZone.Count;
				yield return SimpleCardFlyEffect(CardZone.Discard, CardZone.Draw);
				DrawCount = Battle.DrawZone.Count;
				break;
			case CardZone.Exile:
				ExileCount = Battle.ExileZone.Count;
				yield return SimpleCardFlyEffect(CardZone.Exile, CardZone.Draw);
				DrawCount = Battle.DrawZone.Count;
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
			else if (args.DestinationZone == CardZone.Hand)
			{
				CardTransitionType transitionType2 = action.TransitionType;
				if (transitionType2 == CardTransitionType.Normal || transitionType2 == CardTransitionType.SpecialBegin)
				{
					HandCard handCard3 = CreateHandWidget(args.Card);
					Vector3 position = args.SourceZone switch
					{
						CardZone.Discard => discardZoneButton.transform.position, 
						CardZone.Draw => drawZoneButton.transform.position, 
						CardZone.Exile => exileZoneButton.transform.position, 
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
			else
			{
				yield return SimpleCardFlyEffect(args.SourceZone, args.DestinationZone);
			}
		}
		RefreshAll();
		UpdateAllZoneCount();
	}

	private IEnumerator ViewUpgradeCard(UpgradeCardAction action)
	{
		Card card = action.Card;
		if (card.Zone == CardZone.Hand)
		{
			HandCard handCard = FindHandWidget(card);
			if (handCard != null)
			{
				GameObject obj = UnityEngine.Object.Instantiate(cardUpgrade, handCard.transform);
				AudioManager.PlayUi("UpgradeCardTemp");
				UnityEngine.Object.Destroy(obj, 2f);
			}
		}
		yield return new WaitForSecondsRealtime(0.5f);
		RefreshAll();
	}

	private IEnumerator ViewUpgradeCards(UpgradeCardsAction action)
	{
		Card[] cards = action.Cards;
		foreach (Card card in cards)
		{
			if (card.Zone == CardZone.Hand)
			{
				HandCard handCard = FindHandWidget(card);
				if (handCard != null)
				{
					GameObject obj = UnityEngine.Object.Instantiate(cardUpgrade, handCard.transform);
					AudioManager.PlayUi("UpgradeCardTemp");
					UnityEngine.Object.Destroy(obj, 2f);
				}
			}
		}
		yield return new WaitForSecondsRealtime(0.5f);
		RefreshAll();
	}

	private void UpdateAllZoneCount()
	{
		DiscardCount = Battle.DiscardZone.Count;
		DrawCount = Battle.DrawZone.Count;
		ExileCount = Battle.ExileZone.Count;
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
			bool canUse = _playBoard.UseCardVerify(handWidget.Card);
			handWidget.UpdateEdge(canUse);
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

	public IEnumerator ViewCardFromZone(Card card, CardZone zone)
	{
		Vector3 vector = zone switch
		{
			CardZone.Draw => drawZoneButton.transform.localPosition + new Vector3(200f, 500f), 
			CardZone.Discard => discardZoneButton.transform.localPosition + new Vector3(-200f, 500f), 
			CardZone.Exile => exileZoneButton.transform.localPosition + new Vector3(-200f, 500f), 
			_ => throw new ArgumentOutOfRangeException("zone", zone, $"Cannot view cards from zone {zone}"), 
		};
		CardWidget widget = CreateCardWidget(card);
		Transform transform = widget.transform;
		transform.SetParent(base.transform);
		transform.localPosition = vector + new Vector3(-50f, 0f);
		widget.Card = card;
		CanvasGroup canvasGroup = widget.CanvasGroup;
		canvasGroup.interactable = false;
		DOTween.Sequence().Join(canvasGroup.DOFade(1f, 0.1f)).Join(transform.DOLocalMoveX(50f, 0.1f).SetRelative(isRelative: true).SetEase(Ease.OutCubic))
			.Insert(0.8f, canvasGroup.DOFade(0f, 0.1f).SetLink(widget.gameObject))
			.Insert(0.8f, transform.DOLocalMoveX(50f, 0.1f).SetRelative(isRelative: true).SetEase(Ease.OutCubic))
			.SetUpdate(isIndependentUpdate: true)
			.SetLink(widget.gameObject)
			.OnComplete(() =>
			{
				UnityEngine.Object.Destroy(widget.gameObject);
			});
		yield return new WaitForSecondsRealtime(0.5f);
	}

	private void Awake()
	{
		_rectTransform = GetComponent<RectTransform>();
		_playBoard = GetComponentInParent<PlayBoard>();
		drawZoneButton.onClick.AddListener(_playBoard.ShowDrawZone);
		SimpleTooltipSource.CreateWithTooltipKeyAndArgs(drawZoneButton.gameObject, "DrawZone", 5).WithPosition(TooltipDirection.Top, TooltipAlignment.Min);
		discardZoneButton.onClick.AddListener(_playBoard.ShowDiscardZone);
		SimpleTooltipSource.CreateWithTooltipKey(discardZoneButton.gameObject, "DiscardZone").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
		exileZoneButton.onClick.AddListener(_playBoard.ShowExileZone);
		SimpleTooltipSource.CreateWithTooltipKey(exileZoneButton.gameObject, "ExileZone").WithPosition(TooltipDirection.Top, TooltipAlignment.Max);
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
		DrawCount = battle.DrawZone.Count;
		DiscardCount = battle.DiscardZone.Count;
		ExileCount = battle.ExileZone.Count;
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
		battle.ActionViewer.Register<MoveCardToDrawZoneAction>(ViewMoveCardToDrawZone);
		battle.ActionViewer.Register<MoveCardAction>(ViewMoveCard);
		battle.ActionViewer.Register<UpgradeCardAction>(ViewUpgradeCard);
		battle.ActionViewer.Register<UpgradeCardsAction>(ViewUpgradeCards);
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
		battle.ActionViewer.Unregister<MoveCardToDrawZoneAction>(ViewMoveCardToDrawZone);
		battle.ActionViewer.Unregister<MoveCardAction>(ViewMoveCard);
		battle.ActionViewer.Unregister<UpgradeCardAction>(ViewUpgradeCard);
		battle.ActionViewer.Unregister<UpgradeCardsAction>(ViewUpgradeCards);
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
		foreach (Transform item in cardEffectLayer)
		{
			UnityEngine.Object.Destroy(item.gameObject);
		}
	}
}
