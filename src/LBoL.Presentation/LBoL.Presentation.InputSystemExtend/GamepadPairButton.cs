using System.Collections;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

namespace LBoL.Presentation.InputSystemExtend;

public class GamepadPairButton : GamepadBehaviour
{
	[SerializeField]
	private GamepadButtonCursor bindingCursor;

	[SerializeField]
	private GamepadButtonKey buttonLeft;

	[SerializeField]
	private GamepadButtonKey buttonRight;

	[SerializeField]
	private float valueStep = 1f;

	[SerializeField]
	private GamepadButtonPressType pressType;

	[SerializeField]
	private float holdInterval = 0.1f;

	[SerializeField]
	private UnityEvent<float> onValueChanged;

	private InputAction curActionLeft;

	private InputAction curActionRight;

	private Coroutine leftActionCoroutine;

	private Coroutine rightActionCoroutine;

	protected override void OnEnable()
	{
		base.OnEnable();
		if (!(InputSystem.actions == null))
		{
			curActionLeft = InputSystem.actions.FindAction(GamepadButton.GetButtonActionName(buttonLeft));
			curActionRight = InputSystem.actions.FindAction(GamepadButton.GetButtonActionName(buttonRight));
			if (pressType == GamepadButtonPressType.Press)
			{
				curActionLeft.performed += OnLeftActionPerformed;
				curActionRight.performed += OnRightActionPerformed;
			}
			else if (pressType == GamepadButtonPressType.Hold)
			{
				curActionLeft.started += OnLeftActionStarted;
				curActionLeft.canceled += OnLeftActionCanceled;
				curActionRight.started += OnRightActionStarted;
				curActionRight.canceled += OnRightActionCanceled;
			}
		}
	}

	protected override void OnDisable()
	{
		base.OnDisable();
		if (leftActionCoroutine != null)
		{
			StopCoroutine(leftActionCoroutine);
			leftActionCoroutine = null;
		}
		if (rightActionCoroutine != null)
		{
			StopCoroutine(rightActionCoroutine);
			rightActionCoroutine = null;
		}
		curActionLeft.started -= OnLeftActionStarted;
		curActionLeft.canceled -= OnLeftActionCanceled;
		curActionLeft.performed -= OnLeftActionPerformed;
		curActionLeft = null;
		curActionRight.performed -= OnRightActionPerformed;
		curActionRight.started -= OnRightActionStarted;
		curActionRight.canceled -= OnRightActionCanceled;
		curActionRight = null;
	}

	private void OnLeftActionStarted(InputAction.CallbackContext obj)
	{
		leftActionCoroutine = StartCoroutine(HoldLeftActionCoroutine(obj));
	}

	private void OnLeftActionCanceled(InputAction.CallbackContext obj)
	{
		if (leftActionCoroutine != null)
		{
			StopCoroutine(leftActionCoroutine);
			leftActionCoroutine = null;
		}
	}

	private IEnumerator HoldLeftActionCoroutine(InputAction.CallbackContext obj)
	{
		while (gameObject.activeInHierarchy)
		{
			OnLeftActionPerformed(obj);
			yield return new WaitForSeconds(holdInterval);
		}
	}

	private void OnLeftActionPerformed(InputAction.CallbackContext obj)
	{
		if ((!bindingPanel || IsParentPanelAvailable()) && (!(bindingCursor != null) || bindingCursor.IsSelected))
		{
			onValueChanged.Invoke(0f - valueStep);
		}
	}

	private void OnRightActionStarted(InputAction.CallbackContext obj)
	{
		rightActionCoroutine = StartCoroutine(HoldRightActionCoroutine(obj));
	}

	private void OnRightActionCanceled(InputAction.CallbackContext obj)
	{
		if (rightActionCoroutine != null)
		{
			StopCoroutine(rightActionCoroutine);
			rightActionCoroutine = null;
		}
	}

	private IEnumerator HoldRightActionCoroutine(InputAction.CallbackContext obj)
	{
		while (gameObject.activeInHierarchy)
		{
			OnRightActionPerformed(obj);
			yield return new WaitForSeconds(holdInterval);
		}
	}

	private void OnRightActionPerformed(InputAction.CallbackContext obj)
	{
		if ((!bindingPanel || IsParentPanelAvailable()) && (!(bindingCursor != null) || bindingCursor.IsSelected))
		{
			onValueChanged.Invoke(valueStep);
		}
	}
}
