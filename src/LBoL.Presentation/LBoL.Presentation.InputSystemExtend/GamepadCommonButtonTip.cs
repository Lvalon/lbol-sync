using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadCommonButtonTip : GamepadButtonTip
{
	[SerializeField]
	private Image keyboardOnlyIcon;

	protected override void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
		if (keyboardOnlyIcon != null)
		{
			keyboardOnlyIcon.gameObject.SetActive(inputDevice == InputDeviceType.MouseAndKeyboard);
		}
		base.OnInputDeviceChanged(inputDevice);
	}
}
