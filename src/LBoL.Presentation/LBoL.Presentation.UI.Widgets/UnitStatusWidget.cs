using System;
using System.Collections.Generic;
using System.Linq;
using DG.Tweening;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.Units;
using UnityEngine;
using UnityEngine.UI;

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

	[SerializeField]
	private GamepadButtonCursor unitCursor;

	public UnitView UnitView { get; set; }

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
		unitCursor.OnClick.AddListener(SelectStatusEffectByGamepad);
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
				if ((bool)statusEffectWidget)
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
		if ((bool)statusEffectWidget)
		{
			_statusEffectWidgets.Remove(statusEffectWidget);
			UnityEngine.Object.Destroy(statusEffectWidget.gameObject);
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
		unitCursor.gameObject.SetActive(visible);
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
		StatusEffectWidget statusEffectWidget = UnityEngine.Object.Instantiate(statusEffectTemplate, statusEffectParent);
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
				UnityEngine.Object.Destroy(statusEffectWidget.gameObject);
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

	private void OnEnable()
	{
		Singleton<InputDeviceManager>.Instance.onInputDeviceChanged.AddListener(OnInputDeviceChanged);
		Singleton<GamepadNavigationManager>.Instance.OnPanelUpdate.AddListener(OnPanelUpdate);
	}

	private void OnDisable()
	{
		Singleton<InputDeviceManager>.Instance?.onInputDeviceChanged.RemoveListener(OnInputDeviceChanged);
		Singleton<GamepadNavigationManager>.Instance?.OnPanelUpdate.RemoveListener(OnPanelUpdate);
	}

	public void OnPanelUpdate()
	{
		BackgroundPanel backgroundPanel = null;
		RewardPanel rewardPanel = null;
		try
		{
			backgroundPanel = UiManager.GetPanel<BackgroundPanel>();
		}
		catch (InvalidOperationException)
		{
		}
		try
		{
			rewardPanel = UiManager.GetPanel<RewardPanel>();
		}
		catch (InvalidOperationException)
		{
		}
		if ((bool)backgroundPanel && backgroundPanel.isActiveAndEnabled)
		{
			unitCursor.gameObject.SetActive(value: false);
		}
		else if ((bool)rewardPanel && rewardPanel.isActiveAndEnabled)
		{
			unitCursor.gameObject.SetActive(value: false);
		}
		else
		{
			unitCursor.gameObject.SetActive(_canvasGroup.alpha > 0f);
		}
	}

	public void SelectStatusEffectByGamepad()
	{
		if (_statusEffectWidgets.Count != 0)
		{
			GamepadNavigationManager.AsnycSelectGameObject(_statusEffectWidgets[0].gameObject);
			int num = 1;
			for (int i = 0; i < _statusEffectWidgets.Count && _statusEffectWidgets[i].GetComponent<RectTransform>().anchoredPosition.y == 0f; i++)
			{
				num = i + 1;
			}
			for (int j = 0; j < _statusEffectWidgets.Count; j++)
			{
				Navigation navigation = new Navigation
				{
					mode = Navigation.Mode.Explicit
				};
				int num2 = j - num;
				navigation.selectOnUp = ((num2 >= 0) ? _statusEffectWidgets[num2].GetComponent<Selectable>() : null);
				int num3 = j + num;
				navigation.selectOnDown = ((num3 < _statusEffectWidgets.Count) ? _statusEffectWidgets[num3].GetComponent<Selectable>() : null);
				navigation.selectOnLeft = ((j % num != 0) ? _statusEffectWidgets[j - 1].GetComponent<Selectable>() : null);
				navigation.selectOnRight = (((j + 1) % num != 0 && j + 1 < _statusEffectWidgets.Count) ? _statusEffectWidgets[j + 1].GetComponent<Selectable>() : null);
				_statusEffectWidgets[j].GetComponent<Selectable>().navigation = navigation;
			}
		}
	}

	public void CancelStatusEffectSelection()
	{
		for (int i = 0; i < _statusEffectWidgets.Count; i++)
		{
			_statusEffectWidgets[i].GetComponent<Selectable>().navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
		}
		GamepadNavigationManager.AsnycSelectGameObject(unitCursor.gameObject);
	}

	private void OnInputDeviceChanged(InputDeviceType deviceType)
	{
		if (deviceType != InputDeviceType.Gamepad)
		{
			for (int i = 0; i < _statusEffectWidgets.Count; i++)
			{
				_statusEffectWidgets[i].GetComponent<Selectable>().navigation = new Navigation
				{
					mode = Navigation.Mode.None
				};
			}
			UnitView.HideName();
		}
	}

	public void OnGamepadSelectionChanged(bool selected)
	{
		if (!(UnitView == null))
		{
			if (selected)
			{
				UnitView.ShowName();
			}
			else
			{
				UnitView.HideName();
			}
		}
	}
}
