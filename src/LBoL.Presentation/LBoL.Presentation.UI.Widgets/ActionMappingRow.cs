using System;
using LBoL.Core;
using LBoL.Presentation.I10N;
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

	public InputAction InputAction => _inputAction;

	public event Action ButtonClicked;

	private void Awake()
	{
		keyboardButton.onClick.AddListener(() =>
		{
			ButtonClicked?.Invoke();
		});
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
		}
	}

	public void SetMapping(ActionMapping mapping)
	{
		_actionId = mapping.Id;
		_inputAction = mapping.InputAction;
		actionNameText.text = ("Setting.Actions." + _actionId).Localize();
		Refresh();
	}

	public void Refresh()
	{
		int bindingIndex = _inputAction.GetBindingIndex(InputBinding.MaskByGroup("Keyboard&Mouse"));
		if (bindingIndex >= 0)
		{
			InputBinding inputBinding = _inputAction.bindings[bindingIndex];
			keyboardButtonText.text = inputBinding.ToDisplayString();
		}
		else
		{
			keyboardButtonText.text = "<no-bindings>";
		}
	}
}
