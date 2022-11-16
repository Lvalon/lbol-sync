using LBoL.Base;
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

	[SerializeField]
	private AssociationList<Locale, float> resizeTable;

	[SerializeField]
	private AssociationList<Locale, float> spacingTable;

	private float _originSize;

	private float _originSpacing;

	private void Awake()
	{
		_textComponent = GetComponent<TextMeshProUGUI>();
		_originSize = _textComponent.fontSize;
		_originSpacing = _textComponent.characterSpacing;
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
		if (!string.IsNullOrWhiteSpace(key))
		{
			_textComponent.text = Localization.Localize(key);
		}
		if (resizeTable.TryGetValue(Localization.CurrentLocale, out var value))
		{
			_textComponent.fontSize = _originSize * value;
		}
		else
		{
			_textComponent.fontSize = _originSize;
		}
		if (spacingTable.TryGetValue(Localization.CurrentLocale, out var value2))
		{
			_textComponent.characterSpacing = value2;
		}
		else
		{
			_textComponent.characterSpacing = _originSpacing;
		}
	}
}
