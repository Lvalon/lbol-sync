using System.Collections;
using LBoL.Core;
using LBoL.Presentation.UI;
using LBoL.Presentation.UI.Dialogs;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace LBoL.Presentation.InputSystemExtend;

public class InputDeviceManager : Singleton<InputDeviceManager>
{
	private static bool _gamepadEnabled;

	public UnityEvent<InputDeviceType> OnInputDeviceChanged;

	private bool disableMouseInput;

	private bool _messageSent;

	public static bool GamepadEnabled
	{
		get
		{
			return _gamepadEnabled;
		}
		set
		{
			if (!value)
			{
				foreach (Gamepad item in Gamepad.all)
				{
					InputSystem.DisableDevice(item);
				}
			}
			else
			{
				foreach (Gamepad item2 in Gamepad.all)
				{
					InputSystem.EnableDevice(item2);
				}
			}
			_gamepadEnabled = value;
		}
	}

	public InputDeviceType CurrentInputDevice { get; private set; }

	private void Awake()
	{
		GamepadEnabled = false;
	}

	private void OnEnable()
	{
		InputSystem.onActionChange += UpdateCurrentInputDevice;
	}

	private void OnDisable()
	{
		InputSystem.onActionChange -= UpdateCurrentInputDevice;
	}

	private void UpdateCurrentInputDevice(object obj, InputActionChange change)
	{
		_ = EventSystem.current.currentSelectedGameObject != null;
		if (change != InputActionChange.ActionPerformed)
		{
			return;
		}
		InputAction inputAction = obj as InputAction;
		InputDeviceType deviceType = GetDeviceType(inputAction.activeControl.device);
		if ((disableMouseInput && deviceType == InputDeviceType.MouseAndKeyboard) || deviceType == CurrentInputDevice)
		{
			return;
		}
		Cursor.visible = deviceType == InputDeviceType.MouseAndKeyboard;
		if (deviceType == InputDeviceType.Gamepad && CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			disableMouseInput = true;
			Mouse.current.WarpCursorPosition(Vector2.zero);
			StartCoroutine(EnableMouseInputCorutine());
		}
		CurrentInputDevice = deviceType;
		OnInputDeviceChanged?.Invoke(CurrentInputDevice);
		if (!_messageSent && CurrentInputDevice == InputDeviceType.Gamepad)
		{
			MessageDialog dialog = UiManager.GetDialog<MessageDialog>();
			if (!dialog.IsVisible)
			{
				_messageSent = true;
				dialog.Show(new MessageContent
				{
					TextKey = "GamepadUnfinishedText",
					SubTextKey = "GamepadUnfinishedSubText",
					Buttons = DialogButtons.Confirm
				});
			}
		}
	}

	private InputDeviceType GetDeviceType(InputDevice device)
	{
		if (device is Mouse || device is Keyboard)
		{
			return InputDeviceType.MouseAndKeyboard;
		}
		if (device is Gamepad)
		{
			return InputDeviceType.Gamepad;
		}
		return InputDeviceType.None;
	}

	private IEnumerator EnableMouseInputCorutine()
	{
		yield return null;
		yield return null;
		disableMouseInput = false;
	}
}
