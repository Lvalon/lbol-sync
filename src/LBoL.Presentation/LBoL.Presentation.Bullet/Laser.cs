using System;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Presentation.Effect;
using LBoL.Presentation.Units;
using UnityEngine;

namespace LBoL.Presentation.Bullet;

public sealed class Laser : Projectile
{
	public BoxCollider2D laserCollider;

	private bool _isVanishing;

	private float _vanishCountDown;

	private Vector3 _preVanishScale;

	private bool Attack { get; set; }

	private Vector2 Offset { get; set; }

	private Vector2 Size { get; set; }

	private float Start { get; set; }

	private int AttackTimes { get; set; }

	private LaserConfig Config { get; set; }

	public void Set(LaserConfig config)
	{
		Config = config;
		name = config.Name + "(Laser)";
		Size = config.Size;
		Offset = config.Offset;
		Start = config.Start;
		WidgetEffect = config.Widget;
		HitBodyEffect = config.HitBody;
		HitShieldEffect = config.HitShield;
		HitBlockEffect = config.HitBlock;
		GrazeEffect = config.Graze;
	}

	public override void Spawn()
	{
		base.Spawn();
		if (HitRemainAmount > 0)
		{
			laserCollider.offset = Offset;
			laserCollider.size = Size;
			laserCollider.enabled = true;
			AttackTimes = 0;
			GunManager.AttackingLasers.Add(this);
		}
		else
		{
			laserCollider.enabled = false;
		}
		AudioManager.PlaySfx(Piece.LaunchSfx.IsNullOrEmpty() ? Config.LaunchSfx : Piece.LaunchSfx);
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
		GunManager.AttackingLasers.Remove(this);
		UnityEngine.Object.Destroy(gameObject);
	}

	public void TryToAttack()
	{
		if ((float)LifeTick >= (float)AttackTimes * Launcher.Piece.HitInterval + Start)
		{
			InternalAttack();
			AttackTimes++;
		}
	}

	private void InternalAttack()
	{
		foreach (UnitView target in Gun.Targets)
		{
			if (target != null && target.ActiveCollider != null && laserCollider.IsTouching(target.ActiveCollider))
			{
				HitTarget(target.HitType, target.HitPoint);
				target.Hit(Piece.LastWave);
			}
		}
	}

	private void HitTarget(HitType type, Transform hitPoint)
	{
		switch (type)
		{
		case HitType.Graze:
			Graze(hitPoint);
			break;
		case HitType.Block:
			HitBlock(hitPoint);
			break;
		case HitType.Shield:
			HitShield(hitPoint);
			break;
		case HitType.Body:
			HitBody(hitPoint);
			break;
		default:
			throw new ArgumentOutOfRangeException("type", type, null);
		}
		if (Piece.LastWave || Timer > Piece.LaserLastWave)
		{
			Gun.LastWaveHit();
		}
	}

	private void Graze(Transform hitPoint)
	{
		AudioManager.PlaySfx(Config.GrazeSfx);
		EffectWidget effect = EffectManager.CreateEffect(GrazeEffect, hitPoint);
		ModifyEffect(effect);
	}

	private void HitBlock(Transform hitPoint)
	{
		AudioManager.PlaySfx(Config.HitBlockSfx);
		EffectWidget effect = EffectManager.CreateEffect(HitBlockEffect, hitPoint);
		ModifyEffect(effect);
	}

	private void HitShield(Transform hitPoint)
	{
		AudioManager.PlaySfx(Config.HitShieldSfx);
		EffectWidget effect = EffectManager.CreateEffect(HitShieldEffect, hitPoint);
		ModifyEffect(effect);
	}

	private void HitBody(Transform hitPoint)
	{
		AudioManager.PlaySfx(Piece.LaunchSfx.IsNullOrEmpty() ? Config.HitBodySfx : Piece.HitBodySfx);
		EffectWidget effect = EffectManager.CreateEffect(HitBodyEffect, hitPoint);
		ModifyEffect(effect);
	}
}
