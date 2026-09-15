using DG.Tweening;
using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LBoL.Presentation.InputSystemExtend;

[RequireComponent(typeof(Selectable))]
public class GamepadButtonCursor : GamepadBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler, ISubmitHandler
{
	[SerializeField]
	private Button bindButton;

	[SerializeField]
	private GameObject cursor;

	[SerializeField]
	private GameObject lButton;

	[SerializeField]
	private GameObject rButton;

	[SerializeField]
	private GameObject aButton;

	[SerializeField]
	private GameObject bButton;

	[SerializeField]
	private UnityEvent<bool> onSelectChanged;

	[SerializeField]
	protected UnityEvent onClick;

	private RectTransform lButtonRect;

	private RectTransform rButtonRect;

	private TextMeshProUGUI lButtonText;

	private TextMeshProUGUI rButtonText;

	private Vector2 lButtonInitPos;

	private Vector2 rButtonInitPos;

	private Tween lButtonTween;

	private Tween rButtonTween;

	private RectTransform aButtonRect;

	private RectTransform bButtonRect;

	private CanvasGroup aButtonGroup;

	private CanvasGroup bButtonGroup;

	private Vector2 aButtonInitPos;

	private Vector2 bButtonInitPos;

	private Tween aButtonTween;

	private Tween bButtonTween;

	private bool _isInspecting;

	private const float ButtonPosOffset = 100f;

	private const float ButtonAnimDuration = 0.4f;

	private const float ButtonFadeDuration = 0.3f;

	public bool IsSelected { get; private set; }

	public UnityEvent<bool> OnSelectChanged => onSelectChanged;

	public UnityEvent OnClick => onClick;

	public bool ShowMoveButtonHints { get; set; } = true;

	public bool HasInspectableContent { get; set; }

	public bool IsInspecting
	{
		get
		{
			return _isInspecting;
		}
		set
		{
			if (_isInspecting == value)
			{
				return;
			}
			_isInspecting = value;
			if (_isInspecting)
			{
				if ((bool)aButton)
				{
					aButtonTween?.Kill();
					aButton.SetActive(value: false);
				}
				PlayBButtonAnimation();
			}
			else if ((bool)bButton)
			{
				bButtonTween?.Kill();
				bButton.SetActive(value: false);
			}
		}
	}

	protected void Awake()
	{
		if ((bool)lButton)
		{
			lButtonRect = lButton.GetComponent<RectTransform>();
			lButtonText = lButton.GetComponent<TextMeshProUGUI>();
			if ((bool)lButtonRect)
			{
				lButtonInitPos = lButtonRect.anchoredPosition;
			}
		}
		if ((bool)rButton)
		{
			rButtonRect = rButton.GetComponent<RectTransform>();
			rButtonText = rButton.GetComponent<TextMeshProUGUI>();
			if ((bool)rButtonRect)
			{
				rButtonInitPos = rButtonRect.anchoredPosition;
			}
		}
		if ((bool)aButton)
		{
			aButtonRect = aButton.GetComponent<RectTransform>();
			aButtonGroup = aButton.GetComponent<CanvasGroup>();
			if ((bool)aButtonRect)
			{
				aButtonInitPos = aButtonRect.anchoredPosition;
			}
		}
		if ((bool)bButton)
		{
			bButtonRect = bButton.GetComponent<RectTransform>();
			bButtonGroup = bButton.GetComponent<CanvasGroup>();
			if ((bool)bButtonRect)
			{
				bButtonInitPos = bButtonRect.anchoredPosition;
			}
		}
		OnDeselect(null);
	}

	protected override void OnDisable()
	{
		if (IsSelected)
		{
			InputDeviceManager instance = Singleton<InputDeviceManager>.Instance;
			if ((object)instance != null && instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				EventSystem.current?.SetSelectedGameObject(null);
				GamepadNavigationManager.RefreshSelection();
			}
		}
		aButtonTween?.Kill();
		bButtonTween?.Kill();
		_isInspecting = false;
		OnDeselect(null);
		base.OnDisable();
	}

	public virtual void OnDeselect(BaseEventData eventData)
	{
		IsSelected = false;
		if ((bool)cursor)
		{
			cursor.SetActive(value: false);
		}
		if ((bool)lButton)
		{
			lButtonTween?.Kill();
			lButton.SetActive(value: false);
		}
		if ((bool)rButton)
		{
			rButtonTween?.Kill();
			rButton.SetActive(value: false);
		}
		if ((bool)aButton)
		{
			aButtonTween?.Kill();
			aButton.SetActive(value: false);
		}
		if ((bool)bButton && !_isInspecting)
		{
			bButtonTween?.Kill();
			bButton.SetActive(value: false);
		}
		onSelectChanged?.Invoke(arg0: false);
	}

	public virtual void OnSelect(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			IsSelected = true;
			if ((bool)cursor)
			{
				cursor.SetActive(value: true);
				cursor.transform.DOKill(complete: true);
				DOTween.Sequence().SetUpdate(isIndependentUpdate: true).Append(cursor.transform.DOScale(1.2f, 0.1f).From(0.8f).SetEase(Ease.OutQuad))
					.Append(cursor.transform.DOScale(1f, 0.15f).SetEase(Ease.OutBack));
			}
			PlayLButtonAnimation();
			PlayRButtonAnimation();
			if (HasInspectableContent && !_isInspecting)
			{
				PlayAButtonAnimation();
			}
			else if ((bool)aButton)
			{
				aButton.SetActive(value: false);
			}
			if (!_isInspecting && (bool)bButton)
			{
				bButton.SetActive(value: false);
			}
			onSelectChanged?.Invoke(arg0: true);
		}
	}

	private void PlayLButtonAnimation()
	{
		if (!ShowMoveButtonHints)
		{
			if ((bool)lButton)
			{
				lButtonTween?.Kill();
				lButton.SetActive(value: false);
			}
		}
		else
		{
			PlayButtonAnimation(lButton, lButtonRect, lButtonText, null, lButtonInitPos, Vector2.right, ref lButtonTween);
		}
	}

	private void PlayRButtonAnimation()
	{
		if (!ShowMoveButtonHints)
		{
			if ((bool)rButton)
			{
				rButtonTween?.Kill();
				rButton.SetActive(value: false);
			}
		}
		else
		{
			PlayButtonAnimation(rButton, rButtonRect, rButtonText, null, rButtonInitPos, Vector2.left, ref rButtonTween);
		}
	}

	private void PlayAButtonAnimation()
	{
		PlayButtonAnimation(aButton, aButtonRect, null, aButtonGroup, aButtonInitPos, Vector2.down, ref aButtonTween);
	}

	private void PlayBButtonAnimation()
	{
		PlayButtonAnimation(bButton, bButtonRect, null, bButtonGroup, bButtonInitPos, Vector2.down, ref bButtonTween);
	}

	public void ResetButtonHints()
	{
		ShowMoveButtonHints = true;
	}

	private static void PlayButtonAnimation(GameObject buttonObj, RectTransform rect, TextMeshProUGUI text, CanvasGroup canvasGroup, Vector2 initPos, Vector2 offsetDir, ref Tween tweenRef)
	{
		if (!buttonObj || !rect)
		{
			return;
		}
		buttonObj.SetActive(value: true);
		tweenRef?.Kill();
		rect.anchoredPosition = initPos + offsetDir * 100f;
		Sequence sequence = DOTween.Sequence().SetUpdate(isIndependentUpdate: true);
		sequence.Join(rect.DOAnchorPos(initPos, 0.4f).SetEase(Ease.OutBack));
		if ((bool)canvasGroup)
		{
			canvasGroup.alpha = 0f;
			sequence.Join(DOTween.To(() => canvasGroup.alpha, (float x) =>
			{
				canvasGroup.alpha = x;
			}, 1f, 0.3f).SetEase(Ease.OutCubic));
		}
		else if ((bool)text)
		{
			Color color = text.color;
			text.color = new Color(color.r, color.g, color.b, 0f);
			sequence.Join(text.DOFade(1f, 0.3f).SetEase(Ease.OutCubic));
		}
		tweenRef = sequence;
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			onClick?.Invoke();
			if ((bool)bindButton && bindButton.interactable)
			{
				bindButton.SendMessage("OnPointerClick", new PointerEventData(EventSystem.current), SendMessageOptions.DontRequireReceiver);
			}
		}
	}
}
