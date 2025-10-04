using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LBoL.Base;
using LBoL.Core;
using LBoL.Presentation.UI;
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
		},
		{
			Locale.De,
			0.8f
		},
		{
			Locale.Uk,
			0.8f
		},
		{
			Locale.Hu,
			0.8f
		}
	};

	private TextMeshProUGUI _textComponent;

	[SerializeField]
	private string key;

	[SerializeField]
	private bool isGameData;

	[SerializeField]
	private bool dontResize;

	[SerializeField]
	private AssociationList<Locale, float> resizeTable;

	[SerializeField]
	private AssociationList<Locale, float> spacingTable;

	[SerializeField]
	private Material replaceMaterial;

	private float _originSize;

	private float _originSpacing;

	private TMP_FontAsset _originFont;

	private Material _originMaterial;

	private float GetResize(Locale locale)
	{
		if (resizeTable.TryGetValue(locale, out var value))
		{
			return value;
		}
		if (isGameData || dontResize)
		{
			return 1f;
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
			Locale.De => Locale.En, 
			Locale.Uk => Locale.Ru, 
			Locale.Hu => Locale.En, 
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
		_originFont = _textComponent.font;
		_originMaterial = _textComponent.fontSharedMaterial;
		if ((bool)replaceMaterial)
		{
			SetFontMaterial(_originMaterial);
		}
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

	private void SetFontMaterial(Material mat)
	{
		if (replaceMaterial == null)
		{
			_textComponent.fontSharedMaterial = mat;
			return;
		}
		Material written = UnityEngine.Object.Instantiate(_textComponent.fontSharedMaterial);
		_textComponent.fontSharedMaterial = LocalizationManager.Instance.CopyFontMatStyle(written, replaceMaterial);
	}

	private void OnLocaleChanged()
	{
		Locale currentLocale = Localization.CurrentLocale;
		if (!string.IsNullOrWhiteSpace(key))
		{
			_textComponent.text = Localization.Localize(key);
		}
		float num = 1f;
		if (!isGameData)
		{
			(TMP_FontAsset, Material, float)? currentLocaleFontAndMaterial = LocalizationManager.Instance.GetCurrentLocaleFontAndMaterial(_originFont, _originMaterial);
			if (currentLocaleFontAndMaterial.HasValue)
			{
				_textComponent.font = currentLocaleFontAndMaterial.Value.Item1;
				SetFontMaterial(currentLocaleFontAndMaterial.Value.Item2);
				num = currentLocaleFontAndMaterial.Value.Item3;
			}
		}
		_textComponent.fontSize = _originSize * GetResize(currentLocale) * num;
		_textComponent.characterSpacing = spacingTable.GetValueOrDefault(currentLocale, _originSpacing);
	}

	public bool Validate(List<LocaleFontReplaceEntry> table)
	{
		bool result = true;
		if (table.FirstOrDefault((LocaleFontReplaceEntry e) => e.font == GetComponent<TextMeshProUGUI>().font) == null)
		{
			Debug.LogWarning(GetPath() + " 的字体未在LocalizationManager内定义");
			result = false;
		}
		if (table.FirstOrDefault((LocaleFontReplaceEntry e) => e.material.name == GetComponent<TextMeshProUGUI>().fontSharedMaterial.name.Replace(" (Instance)", "")) == null)
		{
			Debug.LogWarning(GetPath() + " 的材质未在LocalizationManager内定义");
			result = false;
		}
		return result;
		string GetPath()
		{
			GameObject gameObject = base.gameObject;
			StringBuilder stringBuilder = new StringBuilder(gameObject.name);
			Transform parent = gameObject.transform.parent;
			while (parent != null)
			{
				stringBuilder.Insert(0, parent.name + "/");
				parent = parent.parent;
			}
			return stringBuilder.ToString();
		}
	}
}
