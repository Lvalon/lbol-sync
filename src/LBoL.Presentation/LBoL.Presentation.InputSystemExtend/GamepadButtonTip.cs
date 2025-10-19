using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadButtonTip : GamepadBehaviour
{
	[SerializeField]
	private GameObject gamepadTip;

	[SerializeField]
	private GameObject keyboardTip;

	[Tooltip("如果要使提示仅在被摇杆光标选中时显示,请关联该引用,否则置空即可")]
	[SerializeField]
	private GamepadButtonCursor bindingCursor;

	protected override void OnEnable()
	{
		base.OnEnable();
		if ((bool)bindingCursor)
		{
			bindingCursor.OnSelectChanged.AddListener(OnBindingCursorSelectChanged);
		}
		if (bindingPanel)
		{
			Singleton<GamepadNavigationManager>.Instance.OnPanelUpdate.AddListener(UpdateTip);
		}
		else
		{
			UpdateTip();
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if ((bool)bindingCursor)
		{
			bindingCursor.OnSelectChanged.RemoveListener(OnBindingCursorSelectChanged);
		}
		if (bindingPanel)
		{
			Singleton<GamepadNavigationManager>.Instance?.OnPanelUpdate.RemoveListener(UpdateTip);
		}
	}

	protected override void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		UpdateTip();
	}

	private void OnBindingCursorSelectChanged(bool value)
	{
		if (value)
		{
			UpdateTip();
		}
		else if ((bool)gamepadTip)
		{
			gamepadTip.SetActive(value: false);
		}
	}

	private void UpdateTip()
	{
		if (!gamepadTip)
		{
			return;
		}
		if (!IsParentPanelAvailable() && bindingPanel)
		{
			gamepadTip.SetActive(value: false);
			return;
		}
		bool flag = Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad;
		if ((bool)bindingCursor)
		{
			flag = bindingCursor.IsSelected & flag;
		}
		gamepadTip.SetActive(flag);
		if (keyboardTip != null)
		{
			keyboardTip.SetActive(!flag);
		}
	}
}
