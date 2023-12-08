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

	public Intention Intention => _intention;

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
		float num = 0f;
		RectTransform rectTransform;
		if (text.gameObject.activeSelf)
		{
			rectTransform = text.rectTransform;
			num = rectTransform.sizeDelta.x - text.GetPreferredValues(rectTransform.sizeDelta.x, rectTransform.sizeDelta.y).x;
		}
		else
		{
			rectTransform = intentionImage.rectTransform;
		}
		return rectTransform.anchoredPosition.x + rectTransform.sizeDelta.x - num;
	}

	private void Awake()
	{
		_tooltip = gameObject.AddComponent<IntentionTooltipSource>();
		_tooltip.widget = this;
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
		string specialIconName = _intention.GetType().Name;
		if (!_intention.SpecialIconName.IsNullOrEmpty())
		{
			specialIconName = _intention.SpecialIconName;
		}
		Sprite sprite = ResourcesHelper.TryGetIntention(specialIconName);
		if ((object)sprite != null)
		{
			intentionImage.sprite = sprite;
		}
		else
		{
			Debug.LogWarning("Lack of Intention Sprite: " + _intention.GetType().Name);
		}
		accuracyParticle.gameObject.SetActive(value: false);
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
								text.color = DamageColor;
								text.gameObject.SetActive(value: true);
								text.text = damageText2;
							}
							else
							{
								text.gameObject.SetActive(value: false);
							}
						}
						else
						{
							text.gameObject.SetActive(value: false);
						}
					}
					else
					{
						text.text = countDownIntention.Counter.ToString();
						text.color = CountDownColor;
						text.gameObject.SetActive(value: true);
					}
				}
				else
				{
					if (damageText != null)
					{
						text.color = DamageColor;
						text.gameObject.SetActive(value: true);
						text.text = damageText;
					}
					else
					{
						text.gameObject.SetActive(value: false);
					}
					if (spellCardIntention.IsAccuracy)
					{
						text.ForceMeshUpdate();
						accuracyParticle.gameObject.SetActive(value: true);
					}
				}
			}
			else
			{
				text.text = explodeIntention.DamageText;
				text.color = DamageColor;
				text.gameObject.SetActive(value: true);
			}
		}
		else
		{
			text.text = attackIntention.DamageText;
			text.color = DamageColor;
			text.gameObject.SetActive(value: true);
			if (attackIntention.IsAccuracy)
			{
				text.ForceMeshUpdate();
				accuracyParticle.gameObject.SetActive(value: true);
			}
		}
	}
}
