using System;
using DG.Tweening;
using LBoL.Base;
using LBoL.Core;
using LBoL.Presentation.Effect;
using LBoL.Presentation.I10N;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.Units;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class ExhibitWidget : MonoBehaviour, IPointerExitHandler, IEventSystemHandler
{
	[SerializeField]
	private Image image;

	[SerializeField]
	private Sprite defaultImage;

	[SerializeField]
	private TextMeshProUGUI counter;

	[SerializeField]
	private RectTransform effectRoot;

	[SerializeField]
	private AssociationList<Rarity, GameObject> effectTemplates;

	[SerializeField]
	private ExhibitActivating activatingParticle;

	[SerializeField]
	private CommonButtonWidget commonButton;

	[SerializeField]
	private ParticleSystem activeParticle;

	private CanvasGroup _canvasGroup;

	private bool _changed;

	private bool _isActive;

	private bool _isBlackout;

	private Tween _blackoutTween;

	private Exhibit _exhibit;

	public Image MainImage => image;

	public RectTransform RectTransform => (RectTransform)transform;

	public bool ShowBattleStatus { get; set; }

	private static Color BlackoutColor => new Color(0.5f, 0.5f, 0.5f);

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

	private int TooltipId { get; set; }

	public event Action ExhibitClicked;

	public event Action<ExhibitWidget> ExhibitExit;

	private void Awake()
	{
		_canvasGroup = GetComponent<CanvasGroup>();
		commonButton.button.onClick.AddListener(OnExhibitClicked);
	}

	private void LateUpdate()
	{
		if (_changed)
		{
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
		if (ShowBattleStatus)
		{
			if (!_isActive && _exhibit.Active)
			{
				PlayActive();
			}
			if (_isActive && !_exhibit.Active)
			{
				CleanActive();
			}
			if (!_isBlackout && _exhibit.Blackout)
			{
				PlayBlackout();
			}
			if (_isBlackout && !_exhibit.Blackout)
			{
				CleanBlackout();
			}
		}
	}

	private void PlayActive()
	{
		activeParticle.gameObject.SetActive(value: true);
		activeParticle.Play();
		_isActive = true;
	}

	private void CleanActive()
	{
		activeParticle.Stop();
		activeParticle.gameObject.SetActive(value: true);
		_isActive = false;
	}

	private void PlayBlackout()
	{
		_blackoutTween = image.DOColor(BlackoutColor, 0.8f).SetEase(Ease.InCubic);
		_isBlackout = true;
	}

	private void CleanBlackout()
	{
		_blackoutTween.Kill();
		image.color = Color.white;
		_blackoutTween = null;
		_isBlackout = false;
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
		if (_exhibit != null)
		{
			_changed = true;
		}
	}

	private void OnDestroy()
	{
		if (_exhibit != null)
		{
			_exhibit.PropertyChanged -= OnPropertyChanged;
			_exhibit.Activating -= OnActivating;
		}
		DOTween.Kill(_canvasGroup);
	}

	private void OnActivating()
	{
		DOTween.Kill(_canvasGroup, complete: true);
		_canvasGroup.DOFade(0f, 0.1f).SetLoops(6, LoopType.Yoyo);
		if (_exhibit.Battle != null)
		{
			ExhibitActivating exhibitActivating = UnityEngine.Object.Instantiate(activatingParticle, GameDirector.Player.EffectRoot);
			exhibitActivating.OnPropertyChanged(_exhibit);
			UnityEngine.Object.Destroy(exhibitActivating.gameObject, 2f);
		}
	}

	private void OnPropertyChanged()
	{
		_changed = true;
	}

	public void ShowObtained(bool instant = false)
	{
		if (effectTemplates.TryGetValue(_exhibit.Config.Rarity, out var value))
		{
			GameObject gameObject = UnityEngine.Object.Instantiate(value, effectRoot);
			gameObject.GetComponentInChildren<ParticleSystem>().Play();
			UnityEngine.Object.Destroy(gameObject, 2f);
		}
	}

	public void ShowTooltip()
	{
		ExhibitTooltipSource component = GetComponent<ExhibitTooltipSource>();
		if ((bool)component)
		{
			TooltipId = TooltipsLayer.ShowExhibit(component);
		}
	}

	public void HideTooltip()
	{
		if (TooltipId != 0)
		{
			TooltipsLayer.Hide(TooltipId);
			TooltipId = 0;
		}
	}

	private void OnExhibitClicked()
	{
		ExhibitClicked?.Invoke();
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		ExhibitExit?.Invoke(this);
	}
}
