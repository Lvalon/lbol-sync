using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.SaveData;
using LBoL.Presentation;
using LBoL.Presentation.I10N;
using LBoL.Presentation.InputSystemExtend;
using TMPro;
using UnityEngine;

public class GamepadLocalizedButtonText : MonoBehaviour
{
	[SerializeField]
	private string textKey;

	[SerializeField]
	private List<GamepadButtonKey> buttonKeys;

	[SerializeField]
	private bool applyButtonMapping = true;

	private TextMeshProUGUI _textComponent;

	private void Awake()
	{
		_textComponent = GetComponent<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
		OnLocaleChanged();
		L10nManager.LocaleChanged += OnLocaleChanged;
		GameMaster.SettingsChanged += OnSettingsChanged;
	}

	private void OnDisable()
	{
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
		L10nManager.LocaleChanged -= OnLocaleChanged;
		GameMaster.SettingsChanged -= OnSettingsChanged;
	}

	private void OnSettingsChanged(GameSettingsSaveData _)
	{
		OnLocaleChanged();
	}

	private void OnInputDeviceChanged(InputDeviceType _)
	{
		OnLocaleChanged();
	}

	private void OnLocaleChanged()
	{
		if (string.IsNullOrWhiteSpace(textKey))
		{
			return;
		}
		if (buttonKeys.Count > 0)
		{
			string[] array = new string[buttonKeys.Count];
			for (int i = 0; i < buttonKeys.Count; i++)
			{
				array[i] = GamepadInputFormatter.FormatSpriteTag(buttonKeys[i], GamepadInputStyle.Xbox, GamepadFaceButtonBindings.CreateDefault(), applyButtonMapping);
			}
			TextMeshProUGUI textComponent = _textComponent;
			string key = textKey;
			object[] args = array;
			GamepadInputFormatter.SetFormattedText(textComponent, key.LocalizeFormat(args), applyButtonMapping);
		}
		else
		{
			GamepadInputFormatter.SetFormattedText(_textComponent, textKey.LocalizeFormat(), applyButtonMapping);
		}
	}
}
