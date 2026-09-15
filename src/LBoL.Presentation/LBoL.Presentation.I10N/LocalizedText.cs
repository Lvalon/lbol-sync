using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using LBoL.Base;
using LBoL.Core;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI;
using TMPro;
using UnityEngine;
using UnityEngine.TextCore;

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
		},
		{
			Locale.Celtic,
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

	private const float SmallScreenThreshold = 36f;

	private const float SmallScreenAlpha = 2f;

	private const float SmallScreenBeta = 2f;

	private float _originSize;

	private float _originSpacing;

	private TMP_FontAsset _originFont;

	private Material _originMaterial;

	private static bool IsSmallScreenPlatform => PlatformPresentationSettings.isLowResolution;

	private static float ApplySmallScreenScale(float size)
	{
		if (size >= 36f)
		{
			return size;
		}
		float x = 1f - size / 36f;
		float num = 1f + 2f * MathF.Pow(x, 2f);
		return MathF.Round(size * num * 10f) / 10f;
	}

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
			Locale.Celtic => Locale.En, 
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
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
		OnLocaleChanged();
		L10nManager.LocaleChanged += OnLocaleChanged;
	}

	private void OnDisable()
	{
		L10nManager.LocaleChanged -= OnLocaleChanged;
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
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

	private void SetKernForCurrentFont()
	{
		if (!(_textComponent.font == null) && PlatformPresentationSettings.isSwitchLayout)
		{
			if (_textComponent.font.name.Contains("SourceHanSansSC"))
			{
				_textComponent.fontFeatures.Remove(OTL_FeatureTag.kern);
			}
			else if (!_textComponent.fontFeatures.Contains(OTL_FeatureTag.kern))
			{
				_textComponent.fontFeatures.Add(OTL_FeatureTag.kern);
			}
		}
	}

	private void RefreshText()
	{
		if (!string.IsNullOrWhiteSpace(key))
		{
			GamepadInputFormatter.SetFormattedText(_textComponent, Localization.LocalizeFormat(key));
		}
	}

	private void OnInputDeviceChanged(InputDeviceType _)
	{
		RefreshText();
	}

	private void OnLocaleChanged()
	{
		Locale currentLocale = Localization.CurrentLocale;
		RefreshText();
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
		SetKernForCurrentFont();
		float num2 = _originSize * GetResize(currentLocale) * num;
		_textComponent.fontSize = (IsSmallScreenPlatform ? ApplySmallScreenScale(num2) : num2);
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
