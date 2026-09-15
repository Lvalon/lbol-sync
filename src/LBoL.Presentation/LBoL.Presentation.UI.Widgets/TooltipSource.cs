using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Panels;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.UI.Widgets;

public abstract class TooltipSource : MonoBehaviour, IPointerEnterHandler, IEventSystemHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	protected int _id;

	protected bool _visible;

	public abstract RectTransform TargetRectTransform { get; }

	public abstract TooltipPosition[] TooltipPositions { get; }

	public abstract string Title { get; }

	public abstract string Description { get; }

	public virtual float Gap { get; } = 10f;

	public void OnPointerEnter(PointerEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			Show();
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			Hide();
		}
	}

	private void OnEnable()
	{
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
	}

	private void OnInputDeviceChanged(InputDeviceType arg0)
	{
		if (_visible && Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			Hide();
		}
	}

	private void OnDisable()
	{
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
		Hide();
	}

	public void Refresh()
	{
		if (_visible)
		{
			Hide();
			Show();
		}
	}

	protected virtual void Show()
	{
		_visible = true;
		_id = TooltipsLayer.ShowNormal(this);
	}

	protected virtual void Hide()
	{
		_visible = false;
		if (_id != 0)
		{
			TooltipsLayer.Hide(_id);
			_id = 0;
		}
	}

	public void OnGamepadSelectedChanged(bool value)
	{
		InputDeviceManager instance = Singleton<InputDeviceManager>.Instance;
		if ((object)instance != null && instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			if (value && enabled && gameObject.activeSelf)
			{
				Show();
			}
			else
			{
				Hide();
			}
		}
	}

	public void OnSelect(BaseEventData eventData)
	{
		OnGamepadSelectedChanged(value: true);
	}

	public void OnDeselect(BaseEventData eventData)
	{
		OnGamepadSelectedChanged(value: false);
	}
}
