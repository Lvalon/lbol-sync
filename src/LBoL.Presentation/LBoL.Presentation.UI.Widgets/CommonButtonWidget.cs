using System;
using DG.Tweening;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class CommonButtonWidget : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, IPointerClickHandler, ISelectHandler, IDeselectHandler, ISubmitHandler
{
	protected enum ButtonBehavior
	{
		Open,
		Close
	}

	protected enum ButtonWeight
	{
		Normal,
		Light,
		NoSound
	}

	[SerializeField]
	private bool forcePlaySound;

	[SerializeField]
	protected ButtonBehavior buttonBehavior;

	[SerializeField]
	protected ButtonWeight buttonWeight;

	[SerializeField]
	public Button button;

	[SerializeField]
	[Range(1f, 1.2f)]
	protected float hoverScale = 1f;

	[SerializeField]
	protected Transform root;

	private bool _setButtonOnce;

	private bool PlaySound
	{
		get
		{
			if (!forcePlaySound)
			{
				if ((bool)button)
				{
					return button.interactable;
				}
				return false;
			}
			return true;
		}
	}

	protected virtual void OnEnable()
	{
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
	}

	protected virtual void OnDisable()
	{
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
	}

	public virtual void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		OnPointerExit(null);
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
		if (gameObject.activeInHierarchy)
		{
			if (!_setButtonOnce)
			{
				_setButtonOnce = true;
				if (!button)
				{
					button = GetComponent<Button>();
				}
			}
			if (PlaySound)
			{
				switch (buttonWeight)
				{
				case ButtonWeight.Normal:
					AudioManager.Button(2);
					break;
				case ButtonWeight.Light:
					AudioManager.Button(5);
					break;
				default:
					throw new ArgumentOutOfRangeException();
				}
			}
		}
		if (hoverScale > 1f)
		{
			root.DOKill();
			root.DOScale(hoverScale, 0.1f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
		}
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
		if (hoverScale > 1f)
		{
			root.DOKill();
			root.DOScale(1f, 0.1f).SetAutoKill().SetUpdate(isIndependentUpdate: true);
		}
	}

	public virtual void OnPointerClick(PointerEventData eventData)
	{
		if (!PlaySound)
		{
			return;
		}
		switch (buttonWeight)
		{
		case ButtonWeight.Normal:
			switch (buttonBehavior)
			{
			case ButtonBehavior.Open:
				AudioManager.Button();
				break;
			case ButtonBehavior.Close:
				AudioManager.Button(1);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			break;
		case ButtonWeight.Light:
			switch (buttonBehavior)
			{
			case ButtonBehavior.Open:
				AudioManager.Button(3);
				break;
			case ButtonBehavior.Close:
				AudioManager.Button(4);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case ButtonWeight.NoSound:
			break;
		}
	}

	public virtual void OnSelect(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			OnPointerEnter(null);
		}
	}

	public virtual void OnDeselect(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			OnPointerExit(null);
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
			pointerEventData.button = PointerEventData.InputButton.Left;
			OnPointerClick(pointerEventData);
		}
	}
}
