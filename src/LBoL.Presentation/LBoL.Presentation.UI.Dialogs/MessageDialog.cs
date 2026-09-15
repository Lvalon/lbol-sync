using System;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Dialogs;

public class MessageDialog : UiDialog<MessageContent>, IInputActionHandler
{
	[SerializeField]
	private TextMeshProUGUI mainText;

	[SerializeField]
	private TextMeshProUGUI subText;

	[SerializeField]
	private Button singleConfirmButton;

	[SerializeField]
	private Button confirmButton;

	[SerializeField]
	private Button cancelButton;

	private MessageContent _content;

	private CanvasGroup _canvasGroup;

	public DialogResult Result { get; private set; } = DialogResult.Cancel;

	public void Awake()
	{
		singleConfirmButton.onClick.AddListener(OnConfirm);
		confirmButton.onClick.AddListener(OnConfirm);
		cancelButton.onClick.AddListener(OnCancel);
		_canvasGroup = GetComponent<CanvasGroup>();
	}

	public override void OnLocaleChanged()
	{
	}

	protected override void OnShowing(MessageContent payload)
	{
		_content = payload;
		mainText.text = GetTextContent(payload.Text, payload.TextKey, payload.TextArguments) ?? "<null>";
		subText.text = GetTextContent(payload.SubText, payload.SubTextKey, payload.SubTextArguments);
		GamepadNavigationOrigin component;
		if (payload.Buttons == DialogButtons.Confirm)
		{
			singleConfirmButton.gameObject.SetActive(value: true);
			confirmButton.gameObject.SetActive(value: false);
			cancelButton.gameObject.SetActive(value: false);
			if (!singleConfirmButton.gameObject.TryGetComponent<GamepadNavigationOrigin>(out component))
			{
				singleConfirmButton.gameObject.AddComponent<GamepadNavigationOrigin>();
			}
		}
		else
		{
			singleConfirmButton.gameObject.SetActive(value: false);
			confirmButton.gameObject.SetActive(value: true);
			cancelButton.gameObject.SetActive(value: true);
			if (!confirmButton.gameObject.TryGetComponent<GamepadNavigationOrigin>(out component))
			{
				confirmButton.gameObject.AddComponent<GamepadNavigationOrigin>();
			}
		}
		_canvasGroup.interactable = true;
		UiManager.PushActionHandler(this);
		static string GetTextContent(string text, string textKey, object[] arguments)
		{
			if (text != null)
			{
				return text;
			}
			if (textKey != null)
			{
				string text2 = ("MessageDialog." + textKey).Localize();
				if (arguments != null)
				{
					try
					{
						return string.Format(text2, arguments);
					}
					catch (Exception message)
					{
						Debug.LogError(message);
						return "<Error>";
					}
				}
				return text2;
			}
			return null;
		}
	}

	protected override void OnHiding()
	{
		_canvasGroup.interactable = false;
		UiManager.PopActionHandler(this);
		Action onConfirm = _content.OnConfirm;
		Action onCancel = _content.OnCancel;
		Action action = onConfirm;
		Action action2 = onCancel;
		_content = null;
		switch (Result)
		{
		case DialogResult.Confirm:
			action?.Invoke();
			break;
		case DialogResult.Cancel:
			action2?.Invoke();
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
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
