using System;
using System.Collections;
using DG.Tweening;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.Presentation.Effect;
using LBoL.Presentation.InputSystemExtend;
using LBoL.Presentation.UI.ExtraWidgets;
using LBoL.Presentation.Units;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace LBoL.Presentation.UI.Panels;

public class UltimateSkillPanel : UiPanel, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
	[SerializeField]
	private Transform root;

	[SerializeField]
	private CanvasGroup canvasGroup;

	[SerializeField]
	private Image skillImage;

	[SerializeField]
	private Selectable gamepadSelectable;

	[SerializeField]
	private TextMeshProUGUI powerText;

	[SerializeField]
	private Image gauge1;

	[SerializeField]
	private Image gauge2;

	[SerializeField]
	private Image gauge3;

	[SerializeField]
	private Color gauge1FontColor;

	[SerializeField]
	private Color gauge2FontColor;

	[SerializeField]
	private Color gauge3FontColor;

	[SerializeField]
	private ParticleSystem fireParticle1;

	[SerializeField]
	private ParticleSystem fireParticle2;

	[SerializeField]
	private ParticleSystem fireParticle3;

	[SerializeField]
	private ParticleSystem lightParticle;

	private UltimateSkillTooltipSource _descriptionTs;

	private int _currentPower;

	private bool _pendingUse;

	private bool _interactable;

	private bool _shown;

	public override PanelLayer Layer => PanelLayer.Base;

	public Selectable GamepadSelectable => gamepadSelectable;

	private int CurrentPower
	{
		get
		{
			return _currentPower;
		}
		set
		{
			int powerPerLevel = GameRun.Player.PowerPerLevel;
			int num = _currentPower / powerPerLevel;
			_currentPower = value;
			int num2 = _currentPower / powerPerLevel;
			int num3 = _currentPower % powerPerLevel;
			Image image = gauge3;
			image.fillAmount = num2 switch
			{
				0 => 0f, 
				1 => 0f, 
				2 => (float)num3 / (float)powerPerLevel, 
				3 => 1f, 
				_ => 1f, 
			};
			image = gauge2;
			image.fillAmount = num2 switch
			{
				0 => 0f, 
				1 => (float)num3 / (float)powerPerLevel, 
				2 => 1f, 
				3 => 1f, 
				_ => 1f, 
			};
			Image image2 = gauge1;
			float fillAmount = ((num2 != 0) ? 1f : ((float)num3 / (float)powerPerLevel));
			image2.fillAmount = fillAmount;
			if (num != num2)
			{
				if (num2 > num)
				{
					Color color = num2 switch
					{
						1 => gauge1FontColor, 
						2 => gauge2FontColor, 
						3 => gauge3FontColor, 
						_ => gauge2FontColor, 
					};
					ParticleSystem[] componentsInChildren = lightParticle.GetComponentsInChildren<ParticleSystem>();
					for (int i = 0; i < componentsInChildren.Length; i++)
					{
						ParticleSystem.MainModule main = componentsInChildren[i].main;
						main.startColor = color;
					}
					lightParticle.Play(withChildren: true);
					if (num2 == 1)
					{
						fireParticle1.Play(withChildren: true);
					}
					if (num2 == 2)
					{
						fireParticle1.Stop(withChildren: true);
						fireParticle2.Play(withChildren: true);
					}
					if (num2 == 3)
					{
						fireParticle2.Stop(withChildren: true);
						fireParticle3.Play(withChildren: true);
					}
					AudioManager.PlayUi("UltCanUse" + num2);
				}
				else
				{
					if (num == 1)
					{
						fireParticle1.Stop(withChildren: true);
					}
					if (num == 2)
					{
						fireParticle1.Play(withChildren: true);
						fireParticle2.Stop(withChildren: true);
					}
					if (num == 3)
					{
						fireParticle2.Play(withChildren: true);
						fireParticle3.Stop(withChildren: true);
					}
				}
			}
			Color color2 = num2 switch
			{
				1 => gauge1FontColor, 
				2 => gauge2FontColor, 
				3 => gauge3FontColor, 
				_ => Color.white, 
			};
			powerText.text = "<color=#" + ColorUtility.ToHtmlStringRGB(color2) + ">" + _currentPower + " </color>/ " + powerPerLevel;
		}
	}

	public bool IsShown
	{
		get
		{
			return _shown;
		}
		set
		{
			_descriptionTs.enabled = value;
			_shown = value;
			gamepadSelectable.navigation = new Navigation
			{
				mode = (_shown ? Navigation.Mode.Automatic : Navigation.Mode.None)
			};
		}
	}

	public void Awake()
	{
		_currentPower = 0;
		canvasGroup.alpha = 0f;
		_descriptionTs = skillImage.gameObject.AddComponent<UltimateSkillTooltipSource>();
		gamepadSelectable.GetComponent<GamepadButtonCursor>().OnSelectChanged.AddListener(_descriptionTs.OnGamepadSelectedChanged);
		IsShown = false;
		gauge1.fillAmount = 0f;
		gauge2.fillAmount = 0f;
	}

	protected override void OnEnterGameRun()
	{
		UltimateSkill us = GameRun.Player.Us;
		_descriptionTs.Skill = us;
		Sprite sprite = ResourcesHelper.TryGetSprite<UltimateSkill>(us.Id);
		if (sprite != null)
		{
			skillImage.sprite = sprite;
		}
		us.PropertyChanged += OnPropertyChanged;
	}

	protected override void OnEnterBattle()
	{
		Battle.ActionViewer.Register<GainPowerAction>(ViewGainPower);
		Battle.ActionViewer.Register<ConsumePowerAction>(ViewConsumePower);
		Battle.ActionViewer.Register<LosePowerAction>(ViewLosePower);
		_interactable = true;
		OnPowerChanged(instant: true);
	}

	protected override void OnLeaveGameRun()
	{
		GameRun.Player.Us.PropertyChanged -= OnPropertyChanged;
	}

	private void OnPropertyChanged()
	{
	}

	protected override void OnLeaveBattle()
	{
		Battle.ActionViewer.Unregister<GainPowerAction>(ViewGainPower);
		Battle.ActionViewer.Unregister<ConsumePowerAction>(ViewConsumePower);
		Battle.ActionViewer.Unregister<LosePowerAction>(ViewLosePower);
		_interactable = false;
		_pendingUse = false;
	}

	private IEnumerator ViewGainPower(GainPowerAction action)
	{
		Vector3 position = UiManager.GetPanel<PlayBoard>().FindActionSourceWorldPosition(action.Source) ?? Vector3.zero;
		Vector3 targetPosition = CameraController.ScenePositionToWorldPositionInUI(GameDirector.Player.transform.position);
		int num = action.Args.Power;
		int num2 = 0;
		while (num > 8)
		{
			num -= 5;
			num2++;
		}
		for (int i = 0; i < num; i++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.Power,
				TargetPosition = targetPosition
			}, position, UiManager.GetPanel<GameRunVisualPanel>().transform);
		}
		for (int j = 0; j < num2; j++)
		{
			EffectManager.CreateEffectBullet(new Point
			{
				Type = Point.PointType.BigPower,
				TargetPosition = targetPosition
			}, position, UiManager.GetPanel<GameRunVisualPanel>().transform);
		}
		yield return new WaitForSeconds(1.5f);
		GainPower(action.Args.Power);
	}

	private IEnumerator ViewLosePower(LosePowerAction action)
	{
		LosePower(action.Args.Power);
		yield break;
	}

	private IEnumerator ViewConsumePower(ConsumePowerAction action)
	{
		ConsumePower(action.Args.Power);
		_pendingUse = false;
		gamepadSelectable.navigation = new Navigation
		{
			mode = Navigation.Mode.Automatic
		};
		yield break;
	}

	public void GainPower(int value)
	{
		AudioManager.PlayUi((value > 15) ? "UltGain" : "UltGainLittle");
		OnPowerChanged();
	}

	public void LosePower(int value)
	{
		AudioManager.PlayUi("UltLose");
		OnPowerChanged();
	}

	public void ConsumePower(int value)
	{
		OnPowerChanged();
	}

	public void UseUsFromKey()
	{
		if (_interactable)
		{
			if (Singleton<InputDeviceManager>.Instance.CurrentInputDevice == InputDeviceType.Gamepad)
			{
				GamepadNavigationManager.AsnycSelectGameObject(gamepadSelectable.gameObject);
			}
			StartUsingUltimateSkill(fromClick: false);
		}
	}

	private void StartUsingUltimateSkill(bool fromClick)
	{
		if (_pendingUse || !Battle.Player.IsInTurn)
		{
			return;
		}
		UltimateSkill us = Battle.Player.Us;
		if (!us.Available)
		{
			if (us.BattleAvailable)
			{
				UiManager.GetPanel<PlayBoard>().ShowUsUsedThisTurn();
			}
			else
			{
				UiManager.GetPanel<PlayBoard>().ShowUsUsedThisBattle();
			}
			AudioManager.PlayUi("UltCD");
			return;
		}
		if (Battle.Player.Power < us.PowerCost)
		{
			UiManager.GetPanel<PlayBoard>().ShowLowPower();
			AudioManager.PlayUi("UltCantUse");
			return;
		}
		AudioManager.PlayUi("UltClick");
		_pendingUse = true;
		if (us.TargetType == TargetType.SingleEnemy)
		{
			gamepadSelectable.navigation = new Navigation
			{
				mode = Navigation.Mode.None
			};
			UiManager.GetPanel<PlayBoard>().EnableSelector(us, skillImage.transform.position, fromClick);
			return;
		}
		UnitSelector selector = us.TargetType switch
		{
			TargetType.Nobody => UnitSelector.Nobody, 
			TargetType.AllEnemies => UnitSelector.AllEnemies, 
			TargetType.RandomEnemy => UnitSelector.RandomEnemy, 
			TargetType.Self => UnitSelector.Self, 
			TargetType.All => UnitSelector.All, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		UiManager.GetPanel<PlayBoard>().RequestUseUs(selector);
		gamepadSelectable.navigation = new Navigation
		{
			mode = Navigation.Mode.Automatic
		};
		foreach (UnitView item in GameDirector.EnumeratePotentialTargets(us.TargetType))
		{
			item.SelectingVisible = false;
		}
	}

	public void CancelUse()
	{
		gamepadSelectable.navigation = new Navigation
		{
			mode = Navigation.Mode.Automatic
		};
		_pendingUse = false;
	}

	public void ShowInDialog()
	{
		if (!IsShown)
		{
			canvasGroup.DOKill();
			canvasGroup.DOFade(1f, 0.2f);
			IsShown = true;
			OnPowerChanged(instant: true);
		}
	}

	public void HideInDialog()
	{
		canvasGroup.DOKill();
		canvasGroup.DOFade(0f, 0.2f);
		IsShown = false;
	}

	private void OnPowerChanged(bool instant = false)
	{
		if (!IsShown)
		{
			canvasGroup.DOKill();
			_descriptionTs.enabled = true;
			IsShown = true;
			canvasGroup.DOFade(1f, 0.2f);
		}
		DOTween.Kill(gameObject);
		int power = GameRun.Player.Power;
		if (instant)
		{
			CurrentPower = power;
			return;
		}
		DOTween.To(() => CurrentPower, (int value) =>
		{
			CurrentPower = value;
		}, power, 1f).SetTarget(gameObject).SetUpdate(UpdateType.Fixed);
	}

	public void OnPointerEnter(PointerEventData eventData)
	{
		AudioManager.Button(2);
		if (Battle == null)
		{
			return;
		}
		UltimateSkill us = Battle.Player.Us;
		if (_pendingUse || !us.Available || Battle.Player.Power < us.PowerCost)
		{
			return;
		}
		TargetType targetType = Battle.Player.Us.TargetType;
		if (targetType == TargetType.SingleEnemy)
		{
			return;
		}
		foreach (UnitView item in GameDirector.EnumeratePotentialTargets(targetType))
		{
			item.SelectingVisible = true;
		}
	}

	public void OnPointerExit(PointerEventData eventData)
	{
		if (Battle == null || Battle.Player.Us.TargetType == TargetType.SingleEnemy)
		{
			return;
		}
		foreach (UnitView item in GameDirector.EnumeratePotentialTargets(Battle.Player.Us.TargetType))
		{
			item.SelectingVisible = false;
		}
	}

	public void OnPointerDown(PointerEventData eventData)
	{
		if (_interactable && eventData.button == PointerEventData.InputButton.Left && !UiManager.GetPanel<PlayBoard>().IsTempLockedFromMinimize)
		{
			StartUsingUltimateSkill(fromClick: true);
		}
	}

	public void OnPointerUp(PointerEventData eventData)
	{
		if (_interactable && eventData.button == PointerEventData.InputButton.Left)
		{
			UiManager.GetPanel<PlayBoard>().OnPointerUp(eventData);
		}
	}
}
