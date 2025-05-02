using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;

[RequireComponent(typeof(CanvasGroup))]
public class GamepadCanvasSimpleBinder : MonoBehaviour
{
	private CanvasGroup canvasGroup;

	private string panelName;

	private void Start()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		panelName = GetComponent<IInteractablePanel>()?.GetPanelName();
	}

	private void Update()
	{
		if (panelName != null && !(panelName == string.Empty))
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				canvasGroup.interactable = Singleton<GamepadNavigationManager>.Instance.GetTopPanel() == panelName;
			}
			else
			{
				canvasGroup.interactable = true;
			}
		}
	}
}
