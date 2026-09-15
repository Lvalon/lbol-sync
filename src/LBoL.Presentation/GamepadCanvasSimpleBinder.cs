using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using UnityEngine;
using UnityEngine.EventSystems;

[RequireComponent(typeof(CanvasGroup))]
public class GamepadCanvasSimpleBinder : MonoBehaviour
{
	private CanvasGroup canvasGroup;

	private string panelName;

	private bool _wasInteractable;

	private void Start()
	{
		canvasGroup = GetComponent<CanvasGroup>();
		_wasInteractable = canvasGroup.interactable;
		panelName = GetComponent<IInteractablePanel>()?.GetPanelName();
	}

	private void Update()
	{
		if (panelName == null || panelName == string.Empty)
		{
			return;
		}
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			bool flag = Singleton<GamepadNavigationManager>.Instance.GetTopPanel() == panelName;
			if (!flag && _wasInteractable)
			{
				GameObject gameObject = EventSystem.current?.currentSelectedGameObject;
				if (gameObject != null && gameObject.transform.IsChildOf(transform))
				{
					EventSystem.current.SetSelectedGameObject(null);
					GamepadNavigationManager.RefreshSelection();
				}
			}
			canvasGroup.interactable = flag;
			_wasInteractable = flag;
		}
		else
		{
			canvasGroup.interactable = true;
			_wasInteractable = true;
		}
	}
}
