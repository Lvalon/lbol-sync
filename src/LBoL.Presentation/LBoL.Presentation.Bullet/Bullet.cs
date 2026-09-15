using System;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Presentation.Effect;
using LBoL.Presentation.Units;
using UnityEngine;

namespace LBoL.Presentation.Bullet;

public sealed class Bullet : Projectile
{
	private const float ColliderRadius = 0.2f;

	private bool _isVanishing;

	private float _vanishCountDown;

	private Vector3 _preVanishScale;

	private string LaunchEffect { get; set; }

	private BulletConfig Config { get; set; }

	private int HitTicking { get; set; }

	public void Set(BulletConfig config)
	{
		Config = config;
		name = config.Name + "(Bullet)";
		WidgetEffect = config.Widget;
		LaunchEffect = config.Launch;
		HitBodyEffect = config.HitBody;
		HitShieldEffect = config.HitShield;
		HitBlockEffect = config.HitBlock;
		GrazeEffect = config.Graze;
	}

	public override void Tick()
	{
		base.Tick();
		int hitTicking = HitTicking - 1;
		HitTicking = hitTicking;
		if (!Active || HitRemainAmount <= 0 || HitTicking >= 1)
		{
			return;
		}
		Vector2 circleWorldPos = transform.position;
		float circleRadius = 0.2f * Launcher.Scale;
		foreach (UnitView target in Gun.Targets)
		{
			if (target != null && CollisionMath.OverlapCircleVsTarget(circleWorldPos, circleRadius, target.CachedBounds))
			{
				target.Hit(Piece.LastWave, Piece.HitAnimationSpeed);
				HitTarget(target.HitType);
			}
		}
	}

	protected override void FirstTick()
	{
		base.FirstTick();
		Launch();
	}

	protected override void Vanish()
	{
		base.Vanish();
		if (!_isVanishing)
		{
			_isVanishing = true;
			_preVanishScale = transform.localScale;
			float num = Mathf.Max(Piece.VanishV3.x, Piece.VanishV3.y, Piece.VanishV3.z);
			_vanishCountDown = 1f / num;
		}
		else
		{
			_vanishCountDown--;
			if (_vanishCountDown <= 0f)
			{
				transform.localScale = _preVanishScale;
				Die();
			}
			else
			{
				transform.localScale -= new Vector3(_preVanishScale.x * Piece.VanishV3.x, _preVanishScale.y * Piece.VanishV3.y, _preVanishScale.z * Piece.VanishV3.z);
			}
		}
	}

	protected override void Die()
	{
		base.Die();
		GunManager.RecycleBullet(this);
	}

	public override void Spawn()
	{
		_isVanishing = false;
		_vanishCountDown = 0f;
		base.Spawn();
	}

	private void Launch()
	{
		AudioManager.PlaySfx(Piece.LaunchSfx.IsNullOrEmpty() ? Config.LaunchSfx : Piece.LaunchSfx);
		EffectWidget effectWidget = EffectManager.CreateEffect(LaunchEffect, transform);
		if ((object)effectWidget != null)
		{
			effectWidget.transform.rotation = Quaternion.Euler(0f, 0f, Launcher.Angle);
		}
		ModifyEffect(effectWidget);
	}

	private void HitTarget(HitType type)
	{
		if (Piece.LastWave)
		{
			Gun.LastWaveHit();
		}
		HitTicking = HitRemainAmount--;
		switch (type)
		{
		case HitType.Graze:
			Graze();
			break;
		case HitType.Block:
			HitBlock();
			break;
		case HitType.Shield:
			HitShield();
			break;
		case HitType.Body:
			HitBody();
			break;
		default:
			throw new ArgumentOutOfRangeException("type", type, null);
		}
	}

	private void Graze()
	{
		AudioManager.PlaySfx(Config.GrazeSfx);
		EffectWidget effect = EffectManager.CreateEffect(GrazeEffect, transform);
		ModifyEffect(effect);
		LookAtTarget(effect);
	}

	private void HitBlock()
	{
		AudioManager.PlaySfx(Config.HitBlockSfx);
		EffectWidget effect = EffectManager.CreateEffect(HitBlockEffect, transform);
		ModifyEffect(effect);
		LookAtTarget(effect);
		if (!Piece.ZeroHitNotDie && HitRemainAmount < 1)
		{
			Die();
		}
	}

	private void HitShield()
	{
		AudioManager.PlaySfx(Config.HitShieldSfx);
		EffectWidget effect = EffectManager.CreateEffect(HitShieldEffect, transform);
		ModifyEffect(effect);
		LookAtTarget(effect);
		if (!Piece.ZeroHitNotDie && HitRemainAmount < 1)
		{
			Die();
		}
	}

	private void HitBody()
	{
		AudioManager.PlaySfx(Piece.LaunchSfx.IsNullOrEmpty() ? Config.HitBodySfx : Piece.HitBodySfx);
		EffectWidget effect = EffectManager.CreateEffect(HitBodyEffect, transform);
		ModifyEffect(effect);
		LookAtTarget(effect);
		if (!Piece.ZeroHitNotDie && HitRemainAmount < 1)
		{
			Die();
		}
	}

	private void LookAtTarget(EffectWidget effect)
	{
		if ((bool)effect && (bool)Gun.Target && (bool)Gun.Target.transform)
		{
			EffectManager.LookForwardWorldPosition(effect, Gun.Target.transform);
		}
	}
}
