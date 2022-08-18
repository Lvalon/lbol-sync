using DG.Tweening;
using LBoL.Base;
using LBoL.Core;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class ExhibitWidget : MonoBehaviour
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private Sprite defaultImage;

	[SerializeField]
	private TextMeshProUGUI counter;

	[SerializeField]
	private AssociationList<Rarity, ParticleSystem> obtainedParticle;

	private CanvasGroup _canvasGroup;

	private bool _initialized;

	private bool _changed;

	private Exhibit _exhibit;

	public Image MainImage => image;

	public Vector3 CenterWorldPosition
	{
		get
		{
			RectTransform rectTransform = (RectTransform)transform;
			return rectTransform.TransformPoint(rectTransform.rect.center);
		}
	}

	public bool ShowCounter
	{
		get
		{
			return counter.gameObject.activeSelf;
		}
		set
		{
			counter.gameObject.SetActive(value);
		}
	}

	public Exhibit Exhibit
	{
		get
		{
			return _exhibit;
		}
		set
		{
			Initialize();
			if (_exhibit != null)
			{
				_exhibit.PropertyChanged -= OnPropertyChanged;
				_exhibit.Activating -= OnActivating;
			}
			_exhibit = value;
			if (value != null)
			{
				value.PropertyChanged += OnPropertyChanged;
				value.Activating += OnActivating;
				Sprite sprite = ResourcesHelper.TryGetSprite<Exhibit>(value.OverrideIconName ?? value.IconName);
				if ((object)sprite != null)
				{
					image.sprite = sprite;
				}
				else
				{
					image.sprite = defaultImage;
				}
				counter.text = ((value.HasCounter && value.ShowCounter) ? value.Counter.ToString() : string.Empty);
			}
			else
			{
				image.sprite = null;
				counter.text = string.Empty;
			}
		}
	}

	private void Awake()
	{
		Initialize();
	}

	private void LateUpdate()
	{
		if (!_changed)
		{
			return;
		}
		_changed = false;
		counter.text = ((_exhibit.HasCounter && _exhibit.ShowCounter) ? _exhibit.Counter.ToString() : string.Empty);
		string overrideIconName = _exhibit.OverrideIconName;
		if (overrideIconName != null)
		{
			Sprite sprite = ResourcesHelper.TryGetSprite<Exhibit>(overrideIconName);
			if ((object)sprite != null)
			{
				image.sprite = sprite;
			}
		}
	}

	private void Initialize()
	{
		if (!_initialized)
		{
			_canvasGroup = GetComponent<CanvasGroup>();
			_initialized = true;
		}
	}

	private void OnDestroy()
	{
		if (_initialized)
		{
			if (_exhibit != null)
			{
				_exhibit.PropertyChanged -= OnPropertyChanged;
				_exhibit.Activating -= OnActivating;
			}
			DOTween.Kill(_canvasGroup);
		}
	}

	private void OnActivating()
	{
		if (_initialized)
		{
			DOTween.Kill(_canvasGroup, complete: true);
			_canvasGroup.DOFade(0f, 0.1f).SetLoops(6, LoopType.Yoyo);
		}
	}

	private void OnPropertyChanged()
	{
		_changed = true;
	}

	public void ShowObtained(bool instant = false)
	{
		if (!obtainedParticle.TryGetValue(_exhibit.Config.Rarity, out var value))
		{
			return;
		}
		if (!instant)
		{
			value.Play();
			return;
		}
		float t = 0.6f;
		if (_exhibit.Config.Rarity >= Rarity.Shining)
		{
			t = 1f;
		}
		value.Simulate(t, withChildren: true, restart: true);
		value.Play();
	}
}
