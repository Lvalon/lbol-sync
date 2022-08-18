using System;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class VampireBlood : EffectBullet
{
	public float startSpeedMin = 12f;

	public float startSpeedMax = 14f;

	public float freeFlyTime = 0.7f;

	public float absorbSpeed = 14f;

	public Vector3 TargetPosition { get; set; }

	private float Speed { get; set; }

	private float Angle { get; set; }

	private float FinalAngle { get; set; }

	private bool AbsorbFlag { get; set; }

	private float EndTime { get; set; }

	private Vector2 RUnitVector => new Vector2(Mathf.Cos(Angle * ((float)Math.PI / 180f)), Mathf.Sin(Angle * ((float)Math.PI / 180f)));

	private Vector3 Velocity => RUnitVector * Speed * (1f / 60f);

	public VampireBlood()
	{
		EffectName = "VampireHeal";
	}

	public override void FirstTick()
	{
		base.FirstTick();
		Speed = UnityEngine.Random.Range(startSpeedMin, startSpeedMax);
		Angle = UnityEngine.Random.Range(45, 135);
		AbsorbFlag = false;
	}

	public override void Calculation()
	{
		if (!AbsorbFlag)
		{
			Vector2 to = TargetPosition - Position;
			FinalAngle = Vector2.SignedAngle(Vector2.right, to);
			if (Time > freeFlyTime)
			{
				Absorb();
				AbsorbFlag = true;
			}
			else if (to.x > 0f)
			{
				if (FinalAngle - Angle < 0f)
				{
					Angle += (FinalAngle - Angle) * Mathf.Pow(Time / freeFlyTime, 2f);
				}
			}
			else
			{
				if (FinalAngle < 0f)
				{
					FinalAngle += 360f;
				}
				if (FinalAngle - Angle > 0f)
				{
					Angle += (FinalAngle - Angle) * Mathf.Pow(Time / freeFlyTime, 2f);
				}
			}
		}
		Position += Velocity;
		if ((Time > EndTime + freeFlyTime) & AbsorbFlag)
		{
			Speed = 0f;
		}
		if ((Time > EndTime + freeFlyTime + 1f) & AbsorbFlag)
		{
			Die();
		}
	}

	private void Absorb()
	{
		Vector2 vector = TargetPosition - Position;
		Speed = absorbSpeed;
		Angle = FinalAngle;
		EndTime = vector.magnitude / absorbSpeed;
	}

	protected override void Die()
	{
		base.Die();
	}
}
