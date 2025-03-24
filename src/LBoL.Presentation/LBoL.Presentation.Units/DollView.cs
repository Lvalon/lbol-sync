using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using DG.Tweening;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.Presentation.Bullet;
using LBoL.Presentation.UI;
using LBoL.Presentation.UI.Panels;
using LBoL.Presentation.UI.Widgets;
using UnityEngine;

namespace LBoL.Presentation.Units;

public sealed class DollView : MonoBehaviour
{
	[SerializeField]
	private SpriteRenderer spriteRenderer;

	private bool _changed;

	private Doll _doll;

	private Gun _gunInShooting;

	private bool _shootCounting;

	private float _shootTime;

	public DollInfoWidget InfoWidget { get; private set; }

	public Doll Doll
	{
		get
		{
			return _doll;
		}
		set
		{
			if (_doll == value)
			{
				return;
			}
			if (isActiveAndEnabled)
			{
				if (_doll != null)
				{
					UnregisterEventHandlers(_doll);
				}
				if (value != null)
				{
					RegisterEventHandlers(value);
					InfoWidget = UiManager.GetPanel<UnitStatusHud>().CreateDollWidget(value);
					InfoWidget.TargetTransform = transform;
					InfoWidget.name = "DollInfo: " + name;
				}
			}
			_doll = value;
			_changed = true;
			if (_doll != null)
			{
				LoadSpriteAsync(_doll.Id);
			}
		}
	}

	private async UniTask LoadSpriteAsync(string dollName)
	{
		SpriteRenderer spriteRenderer = this.spriteRenderer;
		spriteRenderer.sprite = await ResourcesHelper.LoadSimpleDollSpriteAsync(dollName);
		this.spriteRenderer.color = Color.white;
		if (Doll.Config.Flip)
		{
			this.spriteRenderer.flipX = true;
		}
	}

	private void OnEnable()
	{
		if (_doll != null)
		{
			RegisterEventHandlers(_doll);
			InfoWidget = UiManager.GetPanel<UnitStatusHud>().CreateDollWidget(_doll);
			InfoWidget.TargetTransform = transform;
			InfoWidget.name = "DollInfo: " + name;
		}
		else if ((bool)InfoWidget)
		{
			UnityEngine.Object.Destroy(InfoWidget.gameObject);
		}
		_changed = true;
	}

	private void OnDisable()
	{
		if (_doll != null)
		{
			UnregisterEventHandlers(_doll);
		}
		if ((bool)InfoWidget)
		{
			UnityEngine.Object.Destroy(InfoWidget.gameObject);
		}
	}

	private void RegisterEventHandlers(Doll doll)
	{
		doll.PropertyChanged += OnChanged;
		doll.PassiveActivating += OnPassiveActivating;
		doll.ActiveActivating += OnActiveActivating;
	}

	private void UnregisterEventHandlers(Doll doll)
	{
		doll.PropertyChanged -= OnChanged;
		doll.PassiveActivating -= OnPassiveActivating;
		doll.ActiveActivating -= OnActiveActivating;
	}

	private void LateUpdate()
	{
		if (_changed)
		{
			_changed = false;
			InfoWidget.Refresh();
		}
	}

	public void OnChanged()
	{
		_changed = true;
	}

	private void OnPassiveActivating()
	{
		ShowTriggerEffect();
	}

	private void OnActiveActivating()
	{
		ShowTriggerEffect();
	}

	private void ShowTriggerEffect()
	{
		spriteRenderer.DOFade(0f, 0.1f).SetLoops(2, LoopType.Yoyo).SetLink(gameObject);
	}

	public void Tick()
	{
		if (!_shootCounting)
		{
			return;
		}
		_shootTime += 1f / 60f;
		if (_gunInShooting.LastWaveHitFlag || !_gunInShooting.ForceHitTime.HasValue || !(_shootTime >= _gunInShooting.ForceHitTime))
		{
			return;
		}
		if (_gunInShooting.ForceHitAnimation)
		{
			foreach (UnitView target in _gunInShooting.Targets)
			{
				target.Hit(lastWave: true, _gunInShooting.ForceHitAnimationSpeed, ignoreCoolDown: true);
			}
		}
		_gunInShooting.LastWaveHit();
	}

	public IEnumerator Shoot(string gunName, GunType type, UnitView mainTarget, List<UnitView> targets)
	{
		Gun gun = GunManager.CreateGun(gunName);
		gun.ShootV2 = new Vector2(0.5f, 0.1f);
		gun.transform.position = transform.position + (Vector3)gun.ShootV2;
		gun.Aim(belongToPlayer: true, mainTarget, targets);
		if (type == GunType.Single)
		{
			_gunInShooting = GunManager.GunShoot(gun);
			yield return StartCoroutine(WaitForShowEnd(_gunInShooting.ShootEnd));
			ShowEndActs();
			yield break;
		}
		throw new InvalidOperationException("Doll can only shoot a direct gun now.");
	}

	private void ShowEndActs()
	{
		_gunInShooting = null;
	}

	private IEnumerator WaitForShowEnd(float shootEnd)
	{
		float shootMinTime = Mathf.Max(shootEnd, 0.1f);
		ShootTimeSwitch(on: true);
		yield return new WaitUntil(() => _gunInShooting.LastWaveHitFlag || _shootTime > 5f);
		GameDirector.OnGunHit();
		yield return new WaitUntil(() => _shootTime > shootMinTime || _shootTime > 5f);
		ShootTimeSwitch(on: false);
	}

	private void ShootTimeSwitch(bool on)
	{
		if (on)
		{
			_shootCounting = true;
			_shootTime = 0f;
		}
		else
		{
			_shootCounting = false;
		}
	}
}
