using System;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class Point : EffectBullet
{
	public enum PointType
	{
		Power,
		BigPower,
		Blue,
		BigBlue,
		Money,
		BigMoney,
		SuperBigMoney
	}

	public float startSpeedMin = 3f;

	public float startSpeedMax = 5f;

	public float gravity = 12f;

	public float freeFlyTime = 0.8f;

	public float absorbSpeed = 25f;

	private PointType _type;

	public Vector3 TargetPosition { get; set; }

	private float Speed { get; set; }

	private float Angle { get; set; }

	private bool AbsorbFlag { get; set; }

	private float EndTime { get; set; }

	private Vector2 RUnitVector => new Vector2(Mathf.Cos(Angle * ((float)Math.PI / 180f)), Mathf.Sin(Angle * ((float)Math.PI / 180f)));

	private Vector3 Velocity => RUnitVector * Speed * (1f / 60f);

	public PointType Type
	{
		get
		{
			return _type;
		}
		set
		{
			_type = value;
			EffectName = value switch
			{
				PointType.Power => "PowerPoint", 
				PointType.Blue => "Point", 
				PointType.BigPower => "BigPowerPoint", 
				PointType.BigBlue => "BigPoint", 
				PointType.Money => "Money", 
				PointType.BigMoney => "BigMoney", 
				PointType.SuperBigMoney => "SuperBigMoney", 
				_ => EffectName, 
			};
		}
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
		if (!AbsorbFlag && Time > freeFlyTime)
		{
			Absorb();
			AbsorbFlag = true;
		}
		Position += Velocity;
		if (!AbsorbFlag)
		{
			Position += new Vector3(0f, (0f - gravity) * Time * (1f / 60f), 0f);
		}
		if ((Time > EndTime + freeFlyTime) & AbsorbFlag)
		{
			Die();
		}
	}

	private void Absorb()
	{
		Vector2 to = TargetPosition - Position;
		Speed = absorbSpeed;
		Angle = Vector2.SignedAngle(Vector2.right, to);
		EndTime = to.magnitude / absorbSpeed;
	}

	protected override void Die()
	{
		base.Die();
		PointType type = Type;
		AudioManager.PlaySfx((type == PointType.Money || type == PointType.BigMoney) ? "MoneyGain" : "Point");
	}
}
