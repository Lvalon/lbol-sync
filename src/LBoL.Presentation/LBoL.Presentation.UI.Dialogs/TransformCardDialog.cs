using System;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Dialogs;

public class TransformCardDialog : UiDialog<TransformCardContent>, IInputActionHandler
{
	[SerializeField]
	private CardWidget card;

	[SerializeField]
	private CardWidget transformCard;

	[SerializeField]
	private GameObject randomCard;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private Button cancelButton;

	private TransformCardContent _content;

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

	protected override void OnShowing(TransformCardContent payload)
	{
		if (payload.Card.Unremovable)
		{
			Debug.LogError("Should not transform an unremovable card: " + payload.Card.DebugName + ".");
		}
		_content = payload;
		card.Card = payload.Card.Clone(setGameRun: true);
		if (GameMaster.ShowRandomResult)
		{
			randomCard.SetActive(value: false);
			transformCard.gameObject.SetActive(value: true);
			transformCard.Card = payload.TransformCard.Clone(setGameRun: true);
		}
		else
		{
			randomCard.SetActive(value: true);
			transformCard.gameObject.SetActive(value: false);
		}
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
		transformCard.Card = null;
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
