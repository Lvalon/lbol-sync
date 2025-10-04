using LBoL.Core;
using UnityEngine;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadBehaviour : MonoBehaviour
{
	[SerializeField]
	protected bool bindingPanel = true;

	protected string parentPanelName;

	protected bool isParentPlayPanel;

	protected bool isParentIgnorePlayTempLock;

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
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
		OnInputDeviceChanged(Singleton<InputDeviceManager>.Instance.CurrentInputDevice);
	}

	protected virtual void OnDisable()
	{
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
	}

	protected virtual void OnInputDeviceChanged(InputDeviceType inputDevice)
	{
	}

	public virtual bool IsParentPanelAvailable()
	{
		string topPanel = Singleton<GamepadNavigationManager>.Instance.GetTopPanel();
		if (isParentPlayPanel)
		{
			bool flag = topPanel == "PLAY_BOARD_GROUP" || topPanel == "VnPanel" || topPanel == "GameResultPanel";
			if (isParentIgnorePlayTempLock)
			{
				flag = flag || topPanel == "PLAY_BOARD_TEMP_LOCK";
			}
			return flag;
		}
		return parentPanelName == topPanel;
	}

	protected void FindBindingPanel()
	{
		IInteractablePanel componentInParent = GetComponentInParent<IInteractablePanel>(includeInactive: true);
		if (componentInParent != null)
		{
			parentPanelName = componentInParent.GetPanelName();
			GamepadCanvasPlayBoardBinder componentInParent2 = GetComponentInParent<GamepadCanvasPlayBoardBinder>();
			if (componentInParent2 != null)
			{
				isParentPlayPanel = true;
				isParentIgnorePlayTempLock = componentInParent2.IsIgnorePlayBoardTempLock;
			}
		}
		else
		{
			parentPanelName = "";
			bindingPanel = false;
		}
	}
}
