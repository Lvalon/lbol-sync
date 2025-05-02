using LBoL.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

namespace LBoL.Presentation.InputSystemExtend;

[RequireComponent(typeof(Selectable))]
public class GamepadButtonCursor : GamepadBehaviour, ISelectHandler, IEventSystemHandler, IDeselectHandler, ISubmitHandler
{
	[SerializeField]
	private GameObject cursor;

	[SerializeField]
	private UnityEvent<bool> onSelectChanged;

	[SerializeField]
	protected UnityEvent onClick;

	public bool IsSelected { get; private set; }

	public UnityEvent<bool> OnSelectChanged => onSelectChanged;

	public UnityEvent OnClick => onClick;

	protected void Awake()
	{
		OnDeselect(null);
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		OnDeselect(null);
	}

	public virtual void OnDeselect(BaseEventData eventData)
	{
		IsSelected = false;
		if (cursor != null)
		{
			cursor.SetActive(value: false);
		}
		onSelectChanged?.Invoke(arg0: false);
	}

	public virtual void OnSelect(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			IsSelected = true;
			if (cursor != null)
			{
				cursor.SetActive(value: true);
			}
			onSelectChanged?.Invoke(arg0: true);
		}
	}

	public virtual void OnSubmit(BaseEventData eventData)
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			onClick?.Invoke();
		}
	}

	protected override void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		if (inputDevice != InputDeviceType.Gamepad)
		{
			OnDeselect(null);
		}
	}
}
