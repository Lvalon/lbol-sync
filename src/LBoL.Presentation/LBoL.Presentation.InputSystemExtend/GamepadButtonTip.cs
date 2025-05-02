using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadButtonTip : GamepadBehaviour
{
	[SerializeField]
	private GameObject gamepadTip;

	[Tooltip("如果要使提示仅在被摇杆光标选中时显示,请关联该引用,否则置空即可")]
	[SerializeField]
	private GamepadButtonCursor bindingCursor;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (bindingCursor != null)
		{
			bindingCursor.OnSelectChanged.AddListener(OnBindingCursorSelectChanged);
		}
		if (bindingPanel)
		{
			Singleton<GamepadNavigationManager>.Instance.OnPanelUpdate.AddListener(UpdateTip);
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (bindingCursor != null)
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
		else if (gamepadTip != null)
		{
			gamepadTip.SetActive(value: false);
		}
	}

	private void UpdateTip()
	{
		if (gamepadTip == null)
		{
			return;
		}
		if (!IsParentPanelAvailable())
		{
			gamepadTip.SetActive(value: false);
			return;
		}
		bool flag = Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad;
		if (bindingCursor != null)
		{
			flag = bindingCursor.IsSelected & flag;
		}
		gamepadTip.SetActive(flag);
	}
}
