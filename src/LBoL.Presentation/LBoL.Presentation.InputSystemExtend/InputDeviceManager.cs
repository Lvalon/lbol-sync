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

	public UnityEvent<InputDeviceType> onInputDeviceChanged = new UnityEvent<InputDeviceType>();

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
					_ = item;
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

	private static bool IsSteamDeckRuntime
	{
		get
		{
			if (PlatformHandlerRunner.Instance != null)
			{
				return PlatformHandlerRunner.Instance.PlatformHandler?.IsSteamDeck ?? false;
			}
			return false;
		}
	}

	private void Awake()
	{
		GamepadEnabled = true;
		RuntimeFormatter.SetBuiltinVariable("Gamepad", () => (CurrentInputDevice != InputDeviceType.Gamepad) ? "false" : "true");
	}

	private void Start()
	{
		if (CurrentInputDevice == InputDeviceType.None && IsSteamDeckRuntime)
		{
			SetCurrentInputDevice(InputDeviceType.Gamepad);
			ApplyCursorVisibility(InputDeviceType.Gamepad);
		}
	}

	private void Update()
	{
		if (IsSteamDeckRuntime && CurrentInputDevice != InputDeviceType.MouseAndKeyboard && Cursor.visible)
		{
			Cursor.visible = false;
		}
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
		if (change != InputActionChange.ActionPerformed || !(obj is InputAction { activeControl: not null } inputAction) || SteamDeckKeyboardHandler.IsInputBlocked)
		{
			return;
		}
		InputDevice device = inputAction.activeControl.device;
		InputDeviceType deviceType = GetDeviceType(device);
		switch (deviceType)
		{
		case InputDeviceType.None:
			ApplyCursorVisibility(InputDeviceType.None);
			return;
		case InputDeviceType.MouseAndKeyboard:
			if (_disableMouseInput)
			{
				return;
			}
			break;
		}
		if (deviceType == CurrentInputDevice)
		{
			if (deviceType == InputDeviceType.Gamepad && (!EventSystem.current.currentSelectedGameObject || !EventSystem.current.currentSelectedGameObject.activeInHierarchy) && Singleton<GamepadNavigationManager>.Instance.GetTopPanel() != "INVALID_PANEL")
			{
				GamepadNavigationManager.RefreshSelection();
			}
			return;
		}
		if (!Cursor.visible && deviceType == InputDeviceType.MouseAndKeyboard && !IsSteamDeckRuntime)
		{
			Mouse.current?.WarpCursorPosition(new Vector2(Screen.width / 2, Screen.height / 2));
		}
		ApplyCursorVisibility(deviceType);
		if (deviceType == InputDeviceType.Gamepad && CurrentInputDevice == InputDeviceType.MouseAndKeyboard)
		{
			_disableMouseInput = true;
			Mouse.current?.WarpCursorPosition(Vector2.zero);
			StartCoroutine(EnableMouseInputCoroutine());
		}
		SetCurrentInputDevice(deviceType);
	}

	private static void ApplyCursorVisibility(InputDeviceType inputDevice)
	{
		Cursor.visible = inputDevice == InputDeviceType.MouseAndKeyboard;
	}

	private void SetCurrentInputDevice(InputDeviceType inputDevice)
	{
		if (CurrentInputDevice != inputDevice)
		{
			CurrentInputDevice = inputDevice;
			onInputDeviceChanged.Invoke(CurrentInputDevice);
		}
	}

	private InputDeviceType GetDeviceType(InputDevice device)
	{
		if (IsSteamDeckRuntime && device is Pointer)
		{
			return InputDeviceType.None;
		}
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
