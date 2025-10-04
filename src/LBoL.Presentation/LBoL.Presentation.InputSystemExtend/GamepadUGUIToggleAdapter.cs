using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadUGUIToggleAdapter : MonoBehaviour
{
	private Toggle toggle;

	private void Awake()
	{
		toggle = GetComponent<Toggle>();
	}

	public void SwitchToggle()
	{
		PointerEventData pointerEventData = new PointerEventData(EventSystem.current);
		pointerEventData.button = PointerEventData.InputButton.Left;
		toggle.OnPointerClick(pointerEventData);
	}
}
