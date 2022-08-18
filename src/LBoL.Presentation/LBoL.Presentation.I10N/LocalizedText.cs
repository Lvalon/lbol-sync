using LBoL.Core;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.I10N;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizedText : MonoBehaviour
{
	private TextMeshProUGUI _textComponent;

	[SerializeField]
	private string key;

	private void Awake()
	{
		_textComponent = GetComponent<TextMeshProUGUI>();
		OnLocaleChanged();
		L10nManager.LocaleChanged += OnLocaleChanged;
	}

	private void OnDestroy()
	{
		L10nManager.LocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged()
	{
		if (!string.IsNullOrWhiteSpace(key))
		{
			_textComponent.text = Localization.Localize(key);
		}
	}
}
