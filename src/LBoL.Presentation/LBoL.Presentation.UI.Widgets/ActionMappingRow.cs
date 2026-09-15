using System;
using LBoL.Core;
using LBoL.Presentation.I10N;
using LBoL.Presentation.InputSystemExtend;
using TMPro;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

[DisallowMultipleComponent]
public sealed class ActionMappingRow : MonoBehaviour
{
	[SerializeField]
	private TextMeshProUGUI actionNameText;

	[SerializeField]
	private Button keyboardButton;

	[SerializeField]
	private TextMeshProUGUI keyboardButtonText;

	private string _actionId;

	private InputAction _inputAction;

	private GamepadFaceButton? _gamepadLogical;

	private GamepadFaceButton? _gamepadPhysical;

	public InputAction InputAction => _inputAction;

	public Button NavigationButton => keyboardButton;

	public GameObject NavigationTarget
	{
		get
		{
			if (!(keyboardButton != null))
			{
				return null;
			}
			return keyboardButton.gameObject;
		}
	}

	public event Action ButtonClicked;

	private void Awake()
	{
		keyboardButton.onClick.AddListener(() =>
		{
			ButtonClicked?.Invoke();
		});
		Navigation navigation = keyboardButton.navigation;
		navigation.mode = Navigation.Mode.Vertical;
		keyboardButton.navigation = navigation;
		ConfigureButtonVisualStates();
	}

	private void OnEnable()
	{
		L10nManager.LocaleChanged += OnLocaleChanged;
	}

	private void OnDisable()
	{
		L10nManager.LocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged()
	{
		if (_actionId != null)
		{
			actionNameText.text = ("Setting.Actions." + _actionId).Localize();
			return;
		}
		GamepadFaceButton? gamepadLogical = _gamepadLogical;
		if (gamepadLogical.HasValue)
		{
			GamepadFaceButton valueOrDefault = gamepadLogical.GetValueOrDefault();
			GamepadInputFormatter.SetPhysicalFaceButtonText(actionNameText, valueOrDefault);
		}
	}

	public void SetMapping(ActionMapping mapping)
	{
		_actionId = mapping.Id;
		_inputAction = mapping.InputAction;
		_gamepadLogical = null;
		_gamepadPhysical = null;
		actionNameText.text = ("Setting.Actions." + _actionId).Localize();
		Refresh();
	}

	public void SetGamepadMapping(GamepadFaceButton logical, GamepadFaceButton physical)
	{
		_actionId = null;
		_inputAction = null;
		_gamepadLogical = logical;
		_gamepadPhysical = physical;
		GamepadInputFormatter.SetPhysicalFaceButtonText(actionNameText, logical);
		Refresh();
	}

	public void SetButtonInteractable(bool interactable)
	{
		keyboardButton.interactable = interactable;
	}

	public void Refresh()
	{
		GamepadFaceButton? gamepadPhysical = _gamepadPhysical;
		if (gamepadPhysical.HasValue)
		{
			GamepadFaceButton valueOrDefault = gamepadPhysical.GetValueOrDefault();
			GamepadInputFormatter.SetPhysicalFaceButtonText(keyboardButtonText, valueOrDefault);
			return;
		}
		int bindingIndex = _inputAction.GetBindingIndex(InputBinding.MaskByGroup("Keyboard&Mouse"));
		if (bindingIndex >= 0)
		{
			InputBinding inputBinding = _inputAction.bindings[bindingIndex];
			GamepadInputFormatter.SetFormattedText(keyboardButtonText, inputBinding.ToDisplayString());
		}
		else
		{
			GamepadInputFormatter.SetFormattedText(keyboardButtonText, "<no-bindings>");
		}
	}

	private void ConfigureButtonVisualStates()
	{
		ColorBlock colors = keyboardButton.colors;
		Color color = (colors.selectedColor = colors.highlightedColor);
		colors.pressedColor = new Color(color.r * 0.5f, color.g * 0.5f, color.b * 0.5f, color.a);
		keyboardButton.colors = colors;
	}
}
