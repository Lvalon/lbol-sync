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
	private Button bindButton;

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
			}
			onSelectChanged?.Invoke(arg0: true);
		}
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
