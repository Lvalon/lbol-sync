using System;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Dialogs;

public class RemoveCardDialog : UiDialog<RemoveCardContent>, IInputActionHandler
{
	[SerializeField]
	private CardWidget card;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private Button cancelButton;

	private RemoveCardContent _content;

	private CanvasGroup _canvasGroup;

	public DialogResult Result { get; private set; } = DialogResult.Cancel;

	public void Awake()
	{
		confirmButton.onClick.AddListener(OnConfirm);
		cancelButton.onClick.AddListener(OnCancel);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override void OnLocaleChanged()
	{
	}

	protected override void OnShowing(RemoveCardContent payload)
	{
		if (payload.Card.Unremovable)
		{
			Debug.LogError("Should not remove an unremovable card: " + payload.Card.DebugName + ".");
		}
		_content = payload;
		card.Card = payload.Card.Clone(setGameRun: true);
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
		switch (Result)
		{
		case DialogResult.Confirm:
			_content.OnConfirm?.Invoke();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case DialogResult.Cancel:
			break;
		}
	}

	protected override void OnHided()
	{
		_content = null;
		card.Card = null;
	}

	public void OnConfirm()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button();
		}
		Result = DialogResult.Confirm;
		Hide();
	}

	public void OnCancel()
	{
		if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			AudioManager.Button(1);
		}
		Result = DialogResult.Cancel;
		Hide();
	}
}
