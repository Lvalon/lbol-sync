using System.Collections.Generic;
using System.Linq;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.UI;

public class GamepadCardController : GamepadBehaviour
{
	[SerializeField]
	private GameObject gamepadTipNormal;

	[SerializeField]
	private GameObject gamepadTipBattle;

	private List<GamepadButton> buttonList = new List<GamepadButton>();

	private GamepadCardCursor cursor;

	private GamepadNavigationOrigin navigationOrigin;

	private bool isHandCard;

	public GameObject KeyTipNormal => gamepadTipNormal;

	public GameObject KeyTipBattle => gamepadTipBattle;

	public GamepadCardCursor CardCursor
	{
		get
		{
			if (cursor == null)
			{
				Awake();
			}
			return cursor;
		}
	}

	public bool IsHandCard
	{
		get
		{
			return isHandCard;
		}
		set
		{
			if (cursor == null)
			{
				Awake();
			}
			SetNavigationOrigin(value);
			if (IsHandCard && !value && cursor.IsSelected)
			{
				EventSystem.current.SetSelectedGameObject(null);
				GamepadNavigationManager.RefreshSelection();
			}
			isHandCard = value;
		}
	}

	public bool EnableNavigation
	{
		get
		{
			Selectable component = cursor.GetComponent<Selectable>();
			if ((object)component == null)
			{
				return true;
			}
			return component.navigation.mode != Navigation.Mode.None;
		}
		set
		{
			if (value)
			{
				cursor.GetComponent<Selectable>().navigation = new Navigation
				{
					mode = Navigation.Mode.Automatic
				};
			}
			else
			{
				cursor.GetComponent<Selectable>().navigation = new Navigation
				{
					mode = Navigation.Mode.None
				};
			}
		}
	}

	private void Awake()
	{
		if (!(cursor != null))
		{
			GamepadButton[] components = GetComponents<GamepadButton>();
			foreach (GamepadButton item in components)
			{
				buttonList.Add(item);
			}
			cursor = GetComponentInChildren<GamepadCardCursor>(includeInactive: true);
			cursor.Controller = this;
		}
	}

	public GamepadButton GetGamepadButton(GamepadButtonKey key)
	{
		if (cursor == null)
		{
			Awake();
		}
		return buttonList.Where((GamepadButton x) => x.Button == key).FirstOrDefault();
	}

	public void AddGamepadButton(GamepadButtonKey key, UnityAction onClick = null)
	{
		if (cursor == null)
		{
			Awake();
		}
		GamepadButton gamepadButton = GetGamepadButton(key);
		if (gamepadButton != null && onClick != null)
		{
			gamepadButton.OnClick.AddListener(onClick);
			UpdateTips(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
			return;
		}
		GamepadButton gamepadButton2 = gameObject.AddComponent<GamepadButton>();
		gamepadButton2.Button = key;
		gamepadButton2.BindingCursor = cursor;
		if (onClick != null)
		{
			gamepadButton2.OnClick.AddListener(onClick);
		}
		buttonList.Add(gamepadButton2);
		UpdateTips(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
	}

	public void SetGamepadButtonEnabled(GamepadButtonKey key, bool enabled)
	{
		GamepadButton gamepadButton = GetGamepadButton(key);
		if (!(gamepadButton == null))
		{
			gamepadButton.enabled = enabled;
			UpdateTips(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
		}
	}

	public void SetNavigationOrigin(bool value)
	{
		if (cursor == null)
		{
			Awake();
		}
		if (navigationOrigin == null)
		{
			navigationOrigin = cursor.gameObject.AddComponent<GamepadNavigationOrigin>();
		}
		navigationOrigin.enabled = value;
	}

	protected override void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		UpdateTips(inputDevice);
	}

	private void UpdateTips(InputDeviceType inputDevice)
	{
		if (IsHandCard)
		{
			KeyTipNormal.SetActive(value: false);
			KeyTipBattle.SetActive(value: false);
			return;
		}
		bool flag = inputDevice == InputDeviceType.Gamepad;
		GamepadButton gamepadButton = GetGamepadButton(GamepadButtonKey.X);
		bool active = flag && gamepadButton != null && gamepadButton.enabled;
		KeyTipNormal.SetActive(active);
		KeyTipBattle.SetActive(value: false);
	}
}
