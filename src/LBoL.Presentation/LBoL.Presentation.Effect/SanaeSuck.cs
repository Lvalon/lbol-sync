using System;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class SanaeSuck : EffectBullet
{
	public float absorbSpeed = 14f;

	public int Count;

	public float startSpeed => 9f;

	public float freeFlyTime => 0.7f + (float)Count * 0.013f;

	public Vector3 TargetPosition { get; set; }

	private float Speed { get; set; }

	private float Angle { get; set; }

	private float FinalAngle { get; set; }

	private bool AbsorbFlag { get; set; }

	private float EndTime { get; set; }

	private Vector2 RUnitVector => new Vector2(Mathf.Cos(Angle * (MathF.PI / 180f)), Mathf.Sin(Angle * (MathF.PI / 180f)));

	private Vector3 Velocity => RUnitVector * Speed * (1f / 60f);

	public SanaeSuck(int group)
	{
		EffectName = "SanaeLine";
		Count = group;
	}

	public override void FirstTick()
	{
		EffectManager.ModifyEffect(EffectManager.CreateEffect(EffectName, EffectBulletView.widgetRoot, 0f, 0f, local: true), 1f, Count % 11 + 1);
		FirstTickFlag = false;
		Speed = startSpeed;
		Angle = UnityEngine.Random.Range(30, 150) % 360;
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
