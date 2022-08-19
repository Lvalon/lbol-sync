using System;
using System.Collections;
using DG.Tweening;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.Presentation.Effect;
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
	private TextMeshProUGUI skillName;

	[SerializeField]
	private Image skillImage;

	[SerializeField]
	private TextMeshProUGUI charge;

	[SerializeField]
	private TextMeshProUGUI power;

	[SerializeField]
	private Image gauge1;

	[SerializeField]
	private Image gauge2;

	[SerializeField]
	private Color gauge1FontColor;

	[SerializeField]
	private Color gauge2FontColor;

	[SerializeField]
	private Color gauge1LightColor;

	[SerializeField]
	private Color gauge2LightColor;

	[SerializeField]
	private ParticleSystem fireParticle1;

	[SerializeField]
	private ParticleSystem fireParticle2;

	[SerializeField]
	private ParticleSystem lightParticle;

	private UltimateSkillTooltipSource _descriptionTs;

	private int _currentPowerLevel;

	private bool _pendingUse;

	private bool _interactable;

	private bool _shown;

	public override PanelLayer Layer => PanelLayer.Base;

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
		}
	}

	public void Awake()
	{
		canvasGroup.alpha = 0f;
		_descriptionTs = skillImage.gameObject.AddComponent<UltimateSkillTooltipSource>();
		IsShown = false;
		gauge1.fillAmount = 0f;
		gauge2.fillAmount = 0f;
	}

	protected override void OnEnterGameRun()
	{
		UltimateSkill us = GameRun.Player.Us;
		_descriptionTs.Skill = us;
		skillName.text = us.Name;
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

	private void UltimateSkillButtonClicked()
	{
		if (_pendingUse || !Battle.Player.IsInTurn)
		{
			return;
		}
		UltimateSkill us = Battle.Player.Us;
		if (Battle.Player.Power < us.PowerCost)
		{
			UiManager.GetPanel<PlayBoard>().ShowLowPower();
			AudioManager.PlayUi("UltCantUse");
			return;
		}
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
		if (us.Available && Battle.Player.Power >= us.PowerCost)
		{
			AudioManager.PlayUi("UltClick");
		}
		_pendingUse = true;
		if (us.TargetType == TargetType.SingleEnemy)
		{
			UiManager.GetPanel<PlayBoard>().EnableSelector(us, skillImage.transform.position);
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
		foreach (UnitView item in GameDirector.EnumeratePotentialTargets(us.TargetType))
		{
			item.SelectingVisible = false;
		}
	}

	public void CancelUse()
	{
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
		PlayerUnit player = GameRun.Player;
		float num = (float)player.PowerRemainder / (float)player.PowerPerLevel;
		charge.text = player.PowerLevel + " / " + player.MaxPowerLevel;
		Image image = gauge1;
		Color white = Color.white;
		if (_currentPowerLevel < player.PowerLevel)
		{
			ParticleSystem[] componentsInChildren = lightParticle.GetComponentsInChildren<ParticleSystem>();
			for (int i = 0; i < componentsInChildren.Length; i++)
			{
				ParticleSystem.MainModule main = componentsInChildren[i].main;
				main.startColor = ((player.PowerLevel > 1) ? gauge2LightColor : gauge1LightColor);
			}
			lightParticle.Play();
		}
		if (player.PowerLevel >= 1)
		{
			image.fillAmount = 1f;
			image = gauge2;
			white = gauge1FontColor;
		}
		else
		{
			gauge2.fillAmount = 0f;
		}
		if (player.PowerLevel >= 2)
		{
			white = gauge2FontColor;
			num = 1f;
		}
		if (instant)
		{
			image.fillAmount = num;
			int i = player.PowerLevel;
			if (i < 2)
			{
				switch (i)
				{
				case 1:
					if (!fireParticle1.isPlaying)
					{
						fireParticle1.Play();
						fireParticle2.Stop();
					}
					break;
				case 0:
					fireParticle1.Stop();
					fireParticle2.Stop();
					break;
				}
			}
			else if (!fireParticle2.isPlaying)
			{
				fireParticle2.Play();
				fireParticle1.Stop();
			}
		}
		else
		{
			image.DOFillAmount(num, 0.6f).SetEase(Ease.OutSine).SetAutoKill(autoKillOnCompletion: true)
				.SetUpdate(isIndependentUpdate: true)
				.OnComplete(() =>
				{
					int powerLevel = player.PowerLevel;
					if (powerLevel < 2)
					{
						switch (powerLevel)
						{
						case 1:
							if (!fireParticle1.isPlaying)
							{
								fireParticle1.Play();
								fireParticle2.Stop();
							}
							break;
						case 0:
							fireParticle1.Stop();
							fireParticle2.Stop();
							break;
						}
					}
					else if (!fireParticle2.isPlaying)
					{
						fireParticle2.Play();
						fireParticle1.Stop();
					}
				});
			int num2 = 0;
			if (player.PowerLevel >= 2 && _currentPowerLevel < 2)
			{
				num2 = 2;
			}
			else if (player.PowerLevel >= 1 && _currentPowerLevel < 1)
			{
				num2 = 1;
			}
			if (num2 > 0)
			{
				AudioManager.PlayUi("UltCanUse" + num2);
			}
		}
		power.text = "<color=#" + ColorUtility.ToHtmlStringRGB(white) + ">" + player.Power + " </color>/ " + player.PowerPerLevel;
		_currentPowerLevel = player.PowerLevel;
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
		if (_interactable && eventData.button == PointerEventData.InputButton.Left && !UiManager.GetPanel<PlayBoard>().IsTempLocked)
		{
			UltimateSkillButtonClicked();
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
