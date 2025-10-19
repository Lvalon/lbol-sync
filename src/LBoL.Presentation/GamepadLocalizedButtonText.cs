using System.Collections.Generic;
using LBoL.Core;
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

	private TextMeshProUGUI _textComponent;

	private void Awake()
	{
		_textComponent = GetComponent<TextMeshProUGUI>();
	}

	private void OnEnable()
	{
		OnLocaleChanged();
		L10nManager.LocaleChanged += OnLocaleChanged;
	}

	private void OnDisable()
	{
		L10nManager.LocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged()
	{
		_ = Localization.CurrentLocale;
		if (string.IsNullOrWhiteSpace(textKey))
		{
			return;
		}
		if (buttonKeys.Count > 0)
		{
			string[] array = new string[buttonKeys.Count];
			for (int i = 0; i < buttonKeys.Count; i++)
			{
				array[i] = $"<sprite=\"XboxInput\" name=\"{buttonKeys[i]}\">";
			}
			TextMeshProUGUI textComponent = _textComponent;
			string key = textKey;
			object[] args = array;
			textComponent.text = key.LocalizeFormat(args);
		}
		else
		{
			_textComponent.text = textKey.Localize();
		}
	}
}
