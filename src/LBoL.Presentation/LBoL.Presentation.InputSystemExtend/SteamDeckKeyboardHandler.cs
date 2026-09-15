using System;
using System.Collections;
using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;

namespace LBoL.Presentation.InputSystemExtend;

[DisallowMultipleComponent]
[RequireComponent(typeof(TMP_InputField))]
public sealed class SteamDeckKeyboardHandler : MonoBehaviour, ISubmitHandler, IEventSystemHandler, IPointerClickHandler, IPointerDownHandler
{
	private const int MaxOpenAttempts = 4;

	private const float RetryDelaySeconds = 0.25f;

	private static SteamDeckKeyboardHandler _active;

	private TMP_InputField _inputField;

	private GameObject _returnSelection;

	private BaseInputModule _inputModule;

	private bool _restoreInputModule;

	private bool _restoreReadOnly;

	private bool _wasReadOnly;

	private int _requestId;

	public static bool IsInputBlocked => _active != null;

	public static void Attach(TMP_InputField inputField, GameObject returnSelection)
	{
		if (!inputField.TryGetComponent<SteamDeckKeyboardHandler>(out var component))
		{
			component = inputField.gameObject.AddComponent<SteamDeckKeyboardHandler>();
		}
		component._returnSelection = returnSelection;
	}

	private void Awake()
	{
		_inputField = GetComponent<TMP_InputField>();
	}

	private void OnEnable()
	{
		_inputField.onSelect.AddListener(OnSelected);
	}

	private void OnDisable()
	{
		_inputField.onSelect.RemoveListener(OnSelected);
		_requestId++;
		StopAllCoroutines();
		RestoreInput();
	}

	private void OnSelected(string _)
	{
		TryOpenKeyboard();
	}

	public void OnSubmit(BaseEventData eventData)
	{
		TryOpenKeyboard();
	}

	public void OnPointerClick(PointerEventData eventData)
	{
		if (eventData.button == PointerEventData.InputButton.Left)
		{
			TryOpenKeyboard();
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		TryOpenKeyboard();
	}

	private void TryOpenKeyboard()
	{
		PlatformHandlerRunner instance = PlatformHandlerRunner.Instance;
		if (!IsInputBlocked && isActiveAndEnabled && _inputField.IsInteractable() && !_inputField.readOnly && !(instance == null))
		{
			PlatformHandler platformHandler = instance.PlatformHandler;
			if (platformHandler != null && platformHandler.IsSteamDeck)
			{
				_active = this;
				StartCoroutine(OpenKeyboard(++_requestId));
			}
		}
	}

	private IEnumerator OpenKeyboard(int requestId)
	{
		yield return null;
		PlatformHandlerRunner runner = PlatformHandlerRunner.Instance;
		string description = (_inputField.placeholder as TMP_Text)?.text ?? "";
		if (!IsStillActive(requestId) || !_inputField.IsInteractable() || runner == null || runner.PlatformHandler == null)
		{
			RestoreInput();
			yield break;
		}
		bool opened = false;
		int attempts = 0;
		while (!opened && attempts < 4)
		{
			if (attempts > 0)
			{
				yield return new WaitForSecondsRealtime(0.25f);
				if (!IsStillActive(requestId))
				{
					yield break;
				}
			}
			int num = attempts + 1;
			attempts = num;
			try
			{
				opened = runner.PlatformHandler.TryShowGamepadTextInput(description, _inputField.text, _inputField.characterLimit, (string text) =>
				{
					OnKeyboardDismissed(requestId, text);
				});
			}
			catch (Exception exception)
			{
				Debug.LogException(exception);
				break;
			}
		}
		if (!opened)
		{
			Debug.LogWarning($"[SteamDeckKeyboard] The Steam Deck keyboard was refused {attempts} time(s) for '{name}'.");
			RestoreInput();
			yield break;
		}
		_wasReadOnly = _inputField.readOnly;
		_restoreReadOnly = true;
		_inputField.readOnly = true;
		_inputModule = EventSystem.current?.currentInputModule;
		_restoreInputModule = _inputModule != null && _inputModule.enabled;
		if (_restoreInputModule)
		{
			_inputModule.enabled = false;
		}
		EventSystem.current?.SetSelectedGameObject(null);
		_inputField.DeactivateInputField();
	}

	private bool IsStillActive(int requestId)
	{
		if (this != null && isActiveAndEnabled && requestId == _requestId)
		{
			return _active == this;
		}
		return false;
	}

	private void OnKeyboardDismissed(int requestId, string text)
	{
		if (IsStillActive(requestId))
		{
			if (text != null)
			{
				_inputField.text = ValidateText(_inputField, text);
			}
			StartCoroutine(FinishKeyboard());
		}
	}

	private IEnumerator FinishKeyboard()
	{
		yield return new WaitForSecondsRealtime(0.15f);
		RestoreInput();
		if (_returnSelection != null && _returnSelection.activeInHierarchy && Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
		{
			GamepadNavigationManager.AsnycSelectGameObject(_returnSelection, forceAsnyc: true);
		}
	}

	private void RestoreInput()
	{
		if (_restoreReadOnly)
		{
			_inputField.readOnly = _wasReadOnly;
			_restoreReadOnly = false;
		}
		if (_restoreInputModule && _inputModule != null)
		{
			_inputModule.enabled = true;
		}
		_restoreInputModule = false;
		_inputModule = null;
		if (_active == this)
		{
			_active = null;
		}
	}

	internal static string ValidateText(TMP_InputField inputField, string value)
	{
		string text = "";
		foreach (char c in value)
		{
			if (inputField.characterLimit > 0 && text.Length >= inputField.characterLimit)
			{
				break;
			}
			if (c == '\0' || c == '\r' || c == '\n' || c == '\t')
			{
				continue;
			}
			if (inputField.inputValidator != null)
			{
				int pos = text.Length;
				inputField.inputValidator.Validate(ref text, ref pos, c);
				continue;
			}
			char c2 = ((inputField.onValidateInput != null) ? inputField.onValidateInput(text, text.Length, c) : c);
			if (c2 != '\0')
			{
				text += c2;
			}
		}
		if (text.Length <= 0 || !char.IsHighSurrogate(text[text.Length - 1]))
		{
			return text;
		}
		return text.Substring(0, text.Length - 1);
	}
}
