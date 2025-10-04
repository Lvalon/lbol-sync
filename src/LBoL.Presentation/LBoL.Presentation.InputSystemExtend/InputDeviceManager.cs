using System.Collections;
using LBoL.Core;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace LBoL.Presentation.InputSystemExtend;

public class InputDeviceManager : Singleton<InputDeviceManager>
{
	private static bool _gamepadEnabled;

	public UnityEvent<InputDeviceType> onInputDeviceChanged;

	private bool _disableMouseInput;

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
		GamepadEnabled = true;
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
		if (change != InputActionChange.ActionPerformed)
		{
			return;
		}
		InputAction inputAction = obj as InputAction;
		InputDeviceType deviceType = GetDeviceType(inputAction.activeControl.device);
		if (deviceType == InputDeviceType.MouseAndKeyboard && _disableMouseInput)
		{
			return;
		}
		if (deviceType == CurrentInputDevice)
		{
			if (deviceType == InputDeviceType.Gamepad && (!EventSystem.current.currentSelectedGameObject || !EventSystem.current.currentSelectedGameObject.activeInHierarchy) && Singleton<GamepadNavigationManager>.Instance.GetTopPanel() != "INVALID_PANEL")
			{
				GamepadNavigationManager.RefreshSelection();
			}
			return;
		}
		if (!Cursor.visible && deviceType == InputDeviceType.MouseAndKeyboard)
		{
			Mouse.current.WarpCursorPosition(new Vector2(Screen.width / 2, Screen.height / 2));
		}
		Cursor.visible = deviceType == InputDeviceType.MouseAndKeyboard;
		if (deviceType == InputDeviceType.Gamepad && CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			_disableMouseInput = true;
			Mouse.current.WarpCursorPosition(Vector2.zero);
			StartCoroutine(EnableMouseInputCoroutine());
		}
		CurrentInputDevice = deviceType;
		onInputDeviceChanged?.Invoke(CurrentInputDevice);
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

	private IEnumerator EnableMouseInputCoroutine()
	{
		yield return null;
		yield return null;
		_disableMouseInput = false;
	}
}
