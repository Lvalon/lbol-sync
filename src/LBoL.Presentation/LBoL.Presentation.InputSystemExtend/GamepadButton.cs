using LBoL.Presentation.UI;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadButton : GamepadBehaviour
{
	[SerializeField]
	private GamepadButtonCursor bindingCursor;

	[SerializeField]
	private Button bindButton;

	[SerializeField]
	private GamepadButtonKey button;

	[SerializeField]
	private UnityEvent onClick;

	private InputAction curAction;

	public GamepadButtonKey Button
	{
		get
		{
			return button;
		}
		set
		{
			button = value;
		}
	}

	public GamepadButtonCursor BindingCursor
	{
		get
		{
			return bindingCursor;
		}
		set
		{
			bindingCursor = value;
		}
	}

	public UnityEvent OnClick => onClick;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (button == GamepadButtonKey.None)
		{
			Debug.LogWarning("invalid gamepad key in: " + gameObject.name);
			return;
		}
		curAction = UiManager.FindInputAction(GetButtonActionName(button));
		if (curAction == null)
		{
			Debug.LogWarning("no action found for button : " + GetButtonActionName(button));
		}
		else
		{
			curAction.performed += OnActionPerformed;
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (curAction != null)
		{
			curAction.performed -= OnActionPerformed;
			curAction = null;
		}
	}

	private void OnActionPerformed(InputAction.CallbackContext obj)
	{
		if ((bindingPanel && !IsParentPanelAvailable()) || (bindingCursor != null && !bindingCursor.IsSelected))
		{
			return;
		}
		if (bindButton != null && bindButton.interactable && bindButton.gameObject.activeInHierarchy)
		{
			CanvasGroup componentInParent = bindButton.GetComponentInParent<CanvasGroup>();
			if (componentInParent != null && !componentInParent.interactable)
			{
				return;
			}
			bindButton.SendMessage("OnPointerClick", new PointerEventData(EventSystem.current), SendMessageOptions.DontRequireReceiver);
		}
		onClick?.Invoke();
	}

	public static string GetButtonActionName(GamepadButtonKey buttonType)
	{
		return "Gamepad" + buttonType;
	}
}
