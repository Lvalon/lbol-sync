using System;
using DG.Tweening;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Presentation.UI.Panels;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class BattleManaWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler
{
	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private Image unpooledImage;

	[SerializeField]
	private Image pooledImage;

	[SerializeField]
	private TextMeshProUGUI amountText;

	private Sprite _unpooledImageHighlightSprite;

	private Sprite _pooledImageHighlightSprite;

	private RectTransform _rect;

	private readonly WeakReference<BattleManaPanel> _parent = new WeakReference<BattleManaPanel>(null);

	private int _amount = 1;

	private float _scaleValue;

	public BattleManaPanel Parent
	{
		get
		{
			if (!_parent.TryGetTarget(out var target))
			{
				return null;
			}
			return target;
		}
		set
		{
			_parent.SetTarget(value);
		}
	}

	private float TransitionDuration
	{
		get
		{
			if (!Parent)
			{
				return 0.1f;
			}
			return Parent.TransitionDuration;
		}
	}

	public ManaColor ManaColor { get; private set; }

	public Vector2 TargetPosition { get; private set; }

	public Vector2 CurrentPosition => _rect.anchoredPosition;

	public BattleManaStatus Status { get; private set; }

	public bool IsPooled { get; private set; }

	public int Amount
	{
		get
		{
			return _amount;
		}
		set
		{
			_amount = value;
			if (value > 1)
			{
				amountText.text = value.ToString();
				amountText.gameObject.SetActive(value: true);
			}
			else
			{
				amountText.gameObject.SetActive(value: false);
			}
		}
	}

	public int Index { get; set; }

	private float ScaleValue
	{
		get
		{
			return _scaleValue;
		}
		set
		{
			_scaleValue = value;
			unpooledImage.color = Color.white.WithA(1f - value);
			pooledImage.color = Color.white.WithA(value);
		}
	}

	private bool IsInteractable => Status == BattleManaStatus.Active;

	private void Awake()
	{
		_rect = (RectTransform)transform;
		amountText.gameObject.SetActive(value: false);
	}

	private void OnDestroy()
	{
		StopAllTweens();
	}

	private void StopAllTweens()
	{
		_rect.DOKill();
		canvasGroup.DOKill();
	}

	private void OnButtonClicked(bool rightClick)
	{
		BattleManaPanel parent = Parent;
		if ((object)parent != null && (bool)parent)
		{
			parent.OnBattleManaClicked(this, rightClick);
		}
	}

	public void Init(ManaColor color, Sprite normalSprite, Sprite highlightedSprite, Sprite normalPooledSprite, Sprite highlightedPooledSprite)
	{
		ManaColor = color;
		unpooledImage.sprite = normalSprite;
		_unpooledImageHighlightSprite = highlightedSprite;
		pooledImage.sprite = normalPooledSprite;
		_pooledImageHighlightSprite = highlightedPooledSprite;
	}

	public void ResetStatus()
	{
		StopAllTweens();
		amountText.gameObject.SetActive(value: false);
		canvasGroup.interactable = false;
		Status = BattleManaStatus.Inactive;
	}

	public void Reinit(bool pooled)
	{
		IsPooled = pooled;
		ScaleValue = (pooled ? 1 : 0);
	}

	public void MoveTo(Vector2 toPosition, bool pooled, BattleManaStatus targetStatus)
	{
		BattleManaStatus status = Status;
		if (status == BattleManaStatus.Disappearing || status == BattleManaStatus.Inactive)
		{
			throw new InvalidOperationException($"Cannot move mana {Index} while status = {Status}");
		}
		Status = targetStatus;
		canvasGroup.interactable = targetStatus == BattleManaStatus.Active;
		if (IsPooled != pooled)
		{
			IsPooled = pooled;
			DOTween.To(() => ScaleValue, (float x) =>
			{
				ScaleValue = x;
			}, pooled ? 1 : 0, TransitionDuration).SetUpdate(isIndependentUpdate: true);
		}
		_rect.DOKill();
		_rect.DOAnchorPos(toPosition, TransitionDuration).SetUpdate(isIndependentUpdate: true);
		TargetPosition = toPosition;
	}

	public void Appear(BattleManaStatus status, Vector2 fromPosition, Vector2? toPosition = null)
	{
		if (Status != BattleManaStatus.Inactive)
		{
			throw new InvalidOperationException("Cannot appear active mana widget");
		}
		Status = status;
		canvasGroup.alpha = 0f;
		canvasGroup.interactable = false;
		_rect.anchoredPosition = fromPosition;
		if (toPosition.HasValue)
		{
			Vector2 valueOrDefault = toPosition.GetValueOrDefault();
			_rect.DOAnchorPos(valueOrDefault, TransitionDuration);
			TargetPosition = valueOrDefault;
		}
		else
		{
			TargetPosition = fromPosition;
		}
		canvasGroup.DOFade(1f, TransitionDuration).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
		{
			canvasGroup.interactable = IsInteractable;
		});
	}

	public void InstantAppear(BattleManaStatus status, Vector2 position)
	{
		if (Status != BattleManaStatus.Inactive)
		{
			throw new InvalidOperationException("Cannot appear active mana widget");
		}
		Status = status;
		canvasGroup.alpha = 1f;
		canvasGroup.interactable = IsInteractable;
		_rect.anchoredPosition = position;
		TargetPosition = position;
	}

	public void Disappear(Action onComplete = null)
	{
		canvasGroup.interactable = false;
		_rect.DOKill();
		canvasGroup.DOKill();
		canvasGroup.DOFade(0f, TransitionDuration).SetUpdate(isIndependentUpdate: true).OnComplete(() =>
		{
			onComplete?.Invoke();
		});
	}

	public void Disappear(Vector2 toPosition, Action onComplete = null)
	{
		Disappear(onComplete);
		_rect.DOAnchorPos(toPosition, TransitionDuration).SetUpdate(isIndependentUpdate: true);
	}

	public void Disappear(Vector2 toPosition, bool pooled, Action onComplete = null)
	{
		Disappear(onComplete);
		if (IsPooled != pooled)
		{
			IsPooled = pooled;
			DOTween.To(() => ScaleValue, (float x) =>
			{
				ScaleValue = x;
			}, pooled ? 1 : 0, TransitionDuration).SetUpdate(isIndependentUpdate: true);
		}
		_rect.DOAnchorPos(toPosition, TransitionDuration).SetUpdate(isIndependentUpdate: true);
	}

	public void Consume(Action onComplete = null)
	{
		if (Status != BattleManaStatus.PendingUse)
		{
			throw new InvalidOperationException($"Cannot consume mana {Index} while status = {Status}");
		}
		Status = BattleManaStatus.Disappearing;
		Disappear(TargetPosition, onComplete);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		unpooledImage.overrideSprite = _unpooledImageHighlightSprite;
		pooledImage.overrideSprite = _pooledImageHighlightSprite;
		UiManager.HoveringRightClickInteractionElements = true;
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		unpooledImage.overrideSprite = null;
		pooledImage.overrideSprite = null;
		UiManager.HoveringRightClickInteractionElements = false;
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			AudioManager.PlayUi(IsPooled ? "ManaInactive" : "ManaActive");
			OnButtonClicked(rightClick: false);
		}
		else if (eventData.button == PointerEventData.InputButton.Right)
		{
			AudioManager.PlayUi(IsPooled ? "ManaInactive" : "ManaActive");
			OnButtonClicked(rightClick: true);
		}
	}

	public void OnGamepadSelectedChanged(bool value)
	{
		if (value)
		{
			OnPointerEnter(null);
		}
		else
		{
			OnPointerExit(null);
		}
		Parent?.SetGamepadTipActive(value);
	}

	public void OnGamepadClick()
	{
		AudioManager.PlayUi(IsPooled ? "ManaInactive" : "ManaActive");
		OnButtonClicked(rightClick: false);
	}

	public void OnGamepadSubClick()
	{
		AudioManager.PlayUi(IsPooled ? "ManaInactive" : "ManaActive");
		OnButtonClicked(rightClick: true);
	}
}
