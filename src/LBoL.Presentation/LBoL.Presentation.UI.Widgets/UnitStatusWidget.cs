using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Presentation.UI.Widgets;

public class UnitStatusWidget : MonoBehaviour
{
	private readonly List<StatusEffectWidget> _statusEffectWidgets = new List<StatusEffectWidget>();

	private ScenePositionTier _scenePositionTier;

	private CanvasGroup _canvasGroup;

	private Unit _unit;

	[SerializeField]
	private RectTransform rectTransform;

	[SerializeField]
	private HealthBar hpBar;

	[SerializeField]
	private StatusEffectWidget statusEffectTemplate;

	[SerializeField]
	private Transform statusEffectParent;

	private const float MinBarLength = 240f;

	private const float MaxBarLength = 640f;

	private float _barLength;

	private const float PlayerMinLength = 240f;

	private const float PlayerMaxLength = 640f;

	private const int PlayerMinLengthHp = 45;

	private const int PlayerMaxLengthHp = 120;

	public Unit Unit
	{
		get
		{
			return _unit;
		}
		set
		{
			_unit = value;
			if (value != null)
			{
				SetHpBar();
				SetStatusEffects();
			}
			else
			{
				ClearStatusEffects();
			}
		}
	}

	public Transform TargetTransform
	{
		get
		{
			return _scenePositionTier.TargetTransform;
		}
		set
		{
			if (_scenePositionTier == null)
			{
				Debug.LogError("Setting TargetTransform before Awake");
				_scenePositionTier = GetComponent<ScenePositionTier>() ?? gameObject.AddComponent<ScenePositionTier>();
			}
			_scenePositionTier.TargetTransform = value;
		}
	}

	public float Alpha
	{
		get
		{
			return _canvasGroup.alpha;
		}
		set
		{
			_canvasGroup.alpha = value;
		}
	}

	public float BarLength
	{
		get
		{
			return _barLength;
		}
		set
		{
			_barLength = Mathf.Min(Mathf.Max(value, 240f), 640f);
			rectTransform.sizeDelta = new Vector2(_barLength, rectTransform.sizeDelta.y);
		}
	}

	private void Awake()
	{
		statusEffectTemplate.gameObject.SetActive(value: false);
		_scenePositionTier = GetComponent<ScenePositionTier>() ?? gameObject.AddComponent<ScenePositionTier>();
		_canvasGroup = GetComponent<CanvasGroup>() ?? gameObject.AddComponent<CanvasGroup>();
	}

	private void OnDestroy()
	{
		_canvasGroup.DOKill();
	}

	public void OnAddStatusEffect(StatusEffect effect, StatusEffectAddResult addResult)
	{
		switch (addResult)
		{
		case StatusEffectAddResult.Added:
		{
			StatusEffectWidget statusEffectWidget2 = CreateStatusEffectWidget(effect, setIndex: true);
			statusEffectWidget2.ShowAdded();
			_statusEffectWidgets.Add(statusEffectWidget2);
			break;
		}
		case StatusEffectAddResult.Stacked:
		{
			StatusEffect statusEffect = _unit.GetStatusEffect(effect.GetType());
			if (statusEffect != null)
			{
				StatusEffectWidget statusEffectWidget = FindStatusEffect(statusEffect);
				if (statusEffectWidget != null)
				{
					statusEffectWidget.ShowAdded();
				}
			}
			break;
		}
		default:
			_ = 3;
			break;
		case StatusEffectAddResult.Opposed:
			break;
		}
	}

	public void OnRemoveStatusEffect(StatusEffect effect)
	{
		StatusEffectWidget statusEffectWidget = FindStatusEffect(effect);
		if (statusEffectWidget != null)
		{
			_statusEffectWidgets.Remove(statusEffectWidget);
			Object.Destroy(statusEffectWidget.gameObject);
		}
	}

	public void OnMaxHpChanged()
	{
		if (Unit is PlayerUnit playerUnit)
		{
			SetPlayerHpBarLength(playerUnit.MaxHp);
		}
		TweenHpBar();
	}

	public void OnDamageReceived(DamageInfo damageInfo)
	{
		TweenHpBar();
	}

	public void OnHealingReceived(int healAmount)
	{
		TweenHpBar();
	}

	public void OnBlockShieldChanged()
	{
		TweenHpBar();
	}

	public void OnForceKill()
	{
		TweenHpBar();
	}

	public void SetVisible(bool visible, bool instant = false)
	{
		_canvasGroup.DOKill();
		if (instant)
		{
			_canvasGroup.alpha = (visible ? 1 : 0);
		}
		else
		{
			_canvasGroup.DOFade(visible ? 1 : 0, 0.2f);
		}
	}

	private void SetHpBar()
	{
		hpBar.SetHp(_unit.Hp, _unit.MaxHp);
		hpBar.SetShield(_unit.Shield, _unit.Block);
		hpBar.TweenHp(_unit.Hp, _unit.MaxHp, _unit.Shield, _unit.Block, instant: true);
	}

	private void TweenHpBar()
	{
		hpBar.TweenHp(_unit.Hp, _unit.MaxHp, _unit.Shield, _unit.Block);
	}

	private StatusEffectWidget CreateStatusEffectWidget(StatusEffect effect, bool setIndex)
	{
		StatusEffectWidget statusEffectWidget = Object.Instantiate(statusEffectTemplate, statusEffectParent);
		statusEffectWidget.gameObject.name = "SE: " + effect.Id;
		statusEffectWidget.gameObject.SetActive(value: true);
		statusEffectWidget.StatusEffect = effect;
		if (setIndex)
		{
			int siblingIndex = effect.Owner.StatusEffects.IndexOf(effect);
			statusEffectWidget.transform.SetSiblingIndex(siblingIndex);
		}
		return statusEffectWidget;
	}

	public StatusEffectWidget FindStatusEffect(StatusEffect effect)
	{
		return _statusEffectWidgets.FirstOrDefault((StatusEffectWidget e) => e.StatusEffect == effect);
	}

	private void SetStatusEffects()
	{
		ClearStatusEffects();
		foreach (StatusEffect statusEffect in _unit.StatusEffects)
		{
			_statusEffectWidgets.Add(CreateStatusEffectWidget(statusEffect, setIndex: false));
		}
	}

	public void ClearStatusEffects()
	{
		foreach (StatusEffectWidget statusEffectWidget in _statusEffectWidgets)
		{
			if ((bool)statusEffectWidget)
			{
				Object.Destroy(statusEffectWidget.gameObject);
			}
		}
		_statusEffectWidgets.Clear();
	}

	public void SetPlayerHpBarLength(int maxHp)
	{
		float barLength;
		if (maxHp <= 45)
		{
			barLength = 240f;
		}
		else
		{
			barLength = ((maxHp < 120) ? ((float)(maxHp - 45) / 75f * 400f + 240f) : 640f);
		}
		BarLength = barLength;
	}
}
