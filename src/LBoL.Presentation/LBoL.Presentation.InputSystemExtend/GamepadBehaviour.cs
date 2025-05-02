using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadBehaviour : MonoBehaviour
{
	[SerializeField]
	protected bool bindingPanel = true;

	protected string parentPanelName;

	protected virtual void Start()
	{
		if (bindingPanel && string.IsNullOrEmpty(parentPanelName))
		{
			FindBindingPanel();
		}
	}

	protected virtual void OnEnable()
	{
		if (bindingPanel && string.IsNullOrEmpty(parentPanelName))
		{
			FindBindingPanel();
		}
		Singleton<InputDeviceManager>.Instance.OnInputDeviceChanged.AddListener(OnInputDeviceChanged);
		OnInputDeviceChanged(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
	}

	protected virtual void OnDisable()
	{
		Singleton<InputDeviceManager>.Instance?.OnInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
	}

	protected virtual void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
	}

	public bool IsParentPanelAvailable()
	{
		return parentPanelName == Singleton<GamepadNavigationManager>.Instance.GetTopPanel();
	}

	protected void FindBindingPanel()
	{
		IInteractablePanel componentInParent = GetComponentInParent<IInteractablePanel>(includeInactive: true);
		if (componentInParent != null)
		{
			parentPanelName = componentInParent.GetPanelName();
			return;
		}
		parentPanelName = "";
		bindingPanel = false;
	}
}
