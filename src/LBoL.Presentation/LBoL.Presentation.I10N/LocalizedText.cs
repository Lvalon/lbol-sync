using System;
using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using TMPro;
using UnityEngine;

namespace LBoL.Presentation.I10N;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizedText : MonoBehaviour
{
	private static readonly Dictionary<Locale, float> FinalFallbackResizeTable = new Dictionary<Locale, float>
	{
		{
			Locale.En,
			0.8f
		},
		{
			Locale.ZhHans,
			1f
		},
		{
			Locale.ZhHant,
			1f
		},
		{
			Locale.Ja,
			1f
		},
		{
			Locale.Ru,
			0.8f
		},
		{
			Locale.Es,
			0.8f
		},
		{
			Locale.Pl,
			0.8f
		},
		{
			Locale.Pt,
			0.8f
		},
		{
			Locale.Fr,
			0.8f
		},
		{
			Locale.Tr,
			0.8f
		},
		{
			Locale.Ko,
			1f
		},
		{
			Locale.Vi,
			0.8f
		},
		{
			Locale.It,
			0.8f
		}
	};

	private TextMeshProUGUI _textComponent;

	[SerializeField]
	private string key;

	[SerializeField]
	private AssociationList<Locale, float> resizeTable;

	[SerializeField]
	private AssociationList<Locale, float> spacingTable;

	private float _originSize;

	private float _originSpacing;

	private float GetResize(Locale locale)
	{
		if (resizeTable.TryGetValue(locale, out var value))
		{
			return value;
		}
		Locale locale2 = locale switch
		{
			Locale.En => Locale.En, 
			Locale.ZhHans => Locale.ZhHans, 
			Locale.ZhHant => Locale.ZhHans, 
			Locale.Ja => Locale.ZhHans, 
			Locale.Ru => Locale.En, 
			Locale.Es => Locale.En, 
			Locale.Pl => Locale.En, 
			Locale.Pt => Locale.En, 
			Locale.Fr => Locale.En, 
			Locale.Tr => Locale.En, 
			Locale.Ko => Locale.ZhHans, 
			Locale.Vi => Locale.En, 
			Locale.It => Locale.En, 
			_ => throw new ArgumentOutOfRangeException("locale", locale, null), 
		};
		if (locale2 != locale && resizeTable.TryGetValue(locale2, out var value2))
		{
			return value2;
		}
		return FinalFallbackResizeTable[locale];
	}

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
		Locale currentLocale = Localization.CurrentLocale;
		if (!string.IsNullOrWhiteSpace(key))
		{
			_textComponent.text = Localization.Localize(key);
		}
		_textComponent.fontSize = _originSize * GetResize(currentLocale);
		if (spacingTable.TryGetValue(currentLocale, out var value))
		{
			_textComponent.characterSpacing = value;
		}
		else
		{
			_textComponent.characterSpacing = _originSpacing;
		}
	}
}
