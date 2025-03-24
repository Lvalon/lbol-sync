using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core.Intentions;
using LBoL.Core.Units;
using LBoL.Presentation.I10N;
using LBoL.Presentation.UI.ExtraWidgets;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Widgets;

public class IntentionWidget : MonoBehaviour
{
	private Intention _intention;

	private IntentionTooltipSource _tooltip;

	private bool _changed;

	private bool _isLargeTextSize;

	private const float SmallTextSize = 48f;

	private const float LargeTextSize = 60f;

	public static readonly Color DamageColor = new Color32(221, 116, 115, byte.MaxValue);

	public static readonly Color CountDownColor = new Color32(138, 181, 200, byte.MaxValue);

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private Image intentionImage;

	[SerializeField]
	private GameObject accuracyParticle;

	[SerializeField]
	private TextMeshProUGUI text;

	private RectTransform RectTransform => (RectTransform)transform;

	public Intention Intention => _intention;

	public bool IsLargeTextSize
	{
		get
		{
			return _isLargeTextSize;
		}
		set
		{
			_isLargeTextSize = value;
			text.fontSize = (_isLargeTextSize ? 60f : 48f);
		}
	}

	public void SetIntention(Intention intention, bool forceUpdate)
	{
		ClearHandlers();
		_intention = intention;
		if (intention != null)
		{
			canvasGroup.alpha = 1f;
			if (forceUpdate)
			{
				UpdateProperties();
			}
			else
			{
				_changed = true;
			}
			AddHandlers();
		}
	}

	public float GetWidth()
	{
		if (text.gameObject.activeSelf)
		{
			return RectTransform.sizeDelta.x + text.GetPreferredValues(0f, 0f).x + text.rectTransform.anchoredPosition.x;
		}
		return RectTransform.sizeDelta.x;
	}

	private void Awake()
	{
		_tooltip = gameObject.AddComponent<IntentionTooltipSource>();
		_tooltip.widget = this;
		IsLargeTextSize = GameMaster.IsLargeTooltips;
	}

	private void Start()
	{
		canvasGroup.DOFade(1f, 0.2f).From(0f).SetLink(gameObject);
	}

	private void OnEnable()
	{
		L10nManager.LocaleChanged += OnLocaleChanged;
		_changed = true;
	}

	private void OnDisable()
	{
		L10nManager.LocaleChanged -= OnLocaleChanged;
	}

	private void OnLocaleChanged()
	{
		if (_intention != null)
		{
			_changed = true;
		}
	}

	private void LateUpdate()
	{
		if (_changed)
		{
			UpdateProperties();
			_changed = false;
		}
	}

	private void OnDestroy()
	{
		ClearHandlers();
	}

	private void AddHandlers()
	{
		if (_intention != null)
		{
			_intention.Activating += OnActivating;
		}
	}

	private void ClearHandlers()
	{
		if (_intention != null)
		{
			_intention.Activating -= OnActivating;
		}
	}

	private void OnActivating()
	{
		canvasGroup.DOKill();
		canvasGroup.DOFade(0f, 0.2f).SetLink(gameObject);
	}

	public void UpdateProperties()
	{
		accuracyParticle.gameObject.SetActive(value: false);
		string text = null;
		string suffix = null;
		if (_intention.HiddenInBattle)
		{
			text = "UnknownIntention";
			this.text.gameObject.SetActive(value: false);
		}
		else
		{
			Intention intention = _intention;
			if (!(intention is AttackIntention attackIntention))
			{
				if (!(intention is ExplodeIntention explodeIntention))
				{
					if (!(intention is SpellCardIntention { DamageText: var damageText } spellCardIntention))
					{
						if (!(intention is CountDownIntention countDownIntention))
						{
							if (intention is KokoroDarkIntention { DamageText: var damageText2 })
							{
								if (damageText2 != null)
								{
									this.text.color = DamageColor;
									this.text.gameObject.SetActive(value: true);
									this.text.text = damageText2;
								}
								else
								{
									this.text.gameObject.SetActive(value: false);
								}
							}
							else
							{
								this.text.gameObject.SetActive(value: false);
							}
						}
						else
						{
							this.text.text = countDownIntention.Counter.ToString();
							this.text.color = CountDownColor;
							this.text.gameObject.SetActive(value: true);
						}
					}
					else
					{
						if (damageText != null)
						{
							this.text.color = DamageColor;
							this.text.gameObject.SetActive(value: true);
							this.text.text = damageText;
						}
						else
						{
							this.text.gameObject.SetActive(value: false);
						}
						if (spellCardIntention.IsAccuracy)
						{
							this.text.ForceMeshUpdate();
							accuracyParticle.gameObject.SetActive(value: true);
						}
					}
				}
				else
				{
					this.text.text = explodeIntention.DamageText;
					this.text.color = DamageColor;
					this.text.gameObject.SetActive(value: true);
				}
			}
			else
			{
				this.text.text = attackIntention.DamageText;
				this.text.color = DamageColor;
				this.text.gameObject.SetActive(value: true);
				if (attackIntention.IsAccuracy)
				{
					this.text.ForceMeshUpdate();
					accuracyParticle.gameObject.SetActive(value: true);
				}
				int totalDamage = attackIntention.TotalDamage;
				string text2;
				if (totalDamage < 10)
				{
					text2 = "1";
				}
				else
				{
					text2 = ((totalDamage >= 30) ? "3" : "2");
				}
				suffix = text2;
			}
			text = _intention.GetType().Name;
			if (!_intention.SpecialIconName.IsNullOrEmpty())
			{
				text = _intention.SpecialIconName;
			}
		}
		Sprite sprite = ResourcesHelper.TryGetIntention(text, suffix);
		if ((object)sprite != null)
		{
			intentionImage.sprite = sprite;
		}
		else
		{
			Debug.LogWarning("Lack of Intention Sprite: " + _intention.GetType().Name);
		}
	}
}
