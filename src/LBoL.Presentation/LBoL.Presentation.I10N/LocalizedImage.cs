using LBoL.Base;
using LBoL.Core;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.I10N;

public class LocalizedImage : MonoBehaviour
{
	[SerializeField]
	private AssociationList<Locale, Sprite> spriteTable;

	private Image _image;

	private SpriteRenderer _spriteRenderer;

	private Sprite _originSprite;

	private void Awake()
	{
		_image = GetComponent<Image>();
		if (_image != null)
		{
			_originSprite = _image.sprite;
			return;
		}
		_spriteRenderer = GetComponent<SpriteRenderer>();
		if (_spriteRenderer != null)
		{
			_originSprite = _spriteRenderer.sprite;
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

	private void OnLocaleChanged()
	{
		if (!(_image == null) || !(_spriteRenderer == null))
		{
			Sprite sprite = ((!spriteTable.TryGetValue(Localization.CurrentLocale, out var value) || !(value != null)) ? _originSprite : value);
			if (_image != null)
			{
				_image.sprite = sprite;
			}
			else
			{
				_spriteRenderer.sprite = sprite;
			}
		}
	}
}
