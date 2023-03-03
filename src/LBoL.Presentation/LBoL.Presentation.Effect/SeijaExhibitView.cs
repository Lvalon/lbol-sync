using System;
using DG.Tweening;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class SeijaExhibitView : MonoBehaviour
{
	[SerializeField]
	private Transform exhibitSprite;

	private const float EnterTargetAccelerate = 1f;

	public const float EnterTargetMaxSpeed = 2f;

	private readonly Vector3 initialPosition = new Vector3(0.7f, 1.2f, 0f);

	public Vector3 center;

	public float orbitRadius = 1.6f;

	public float cycleTime = 8f;

	public float halfCycleAmpY;

	public float tilt = 45f;

	public float phase;

	public float orbitAngleOffset;

	public bool clockwise;

	public float orbitAnglePerSecond = 3f;

	private float _angle;

	private float _orbitAngle;

	public Vector3 Position { get; set; }

	public Vector3 TargetPosition { get; set; }

	public bool InTargetPosition { get; set; }

	public float EnterTargetSpeed { get; set; }

	public float StartStopTimer { get; set; }

	private void OnEnable()
	{
		exhibitSprite.DOLocalRotate(new Vector3(0f, 0f, 20f), 5f).From(new Vector3(0f, 0f, -20f)).SetEase(Ease.InOutSine)
			.SetLoops(-1, LoopType.Yoyo)
			.SetUpdate(isIndependentUpdate: true);
		Position = initialPosition;
		transform.localPosition = Position;
		InTargetPosition = false;
		EnterTargetSpeed = 0f;
		StartStopTimer = 0.5f;
	}

	public void Calculation(float time, float deltaTime)
	{
		if (StartStopTimer > 0f)
		{
			StartStopTimer -= deltaTime;
			return;
		}
		_orbitAngle = time * orbitAnglePerSecond + orbitAngleOffset;
		_angle = time / cycleTime * 2f * MathF.PI + phase;
		if (clockwise)
		{
			_angle = 0f - _angle;
		}
		Vector3 vector = new Vector3(orbitRadius * Mathf.Cos(_angle), 0f, orbitRadius * Mathf.Sin(_angle));
		vector = Quaternion.AngleAxis(tilt, Vector3.forward) * vector;
		vector = Quaternion.AngleAxis(_orbitAngle, Vector3.up) * vector;
		vector += center;
		if (halfCycleAmpY != 0f)
		{
			float num = time / cycleTime;
			float f = (num - (float)Mathf.FloorToInt(num)) * 4f * MathF.PI;
			Vector3 vector2 = new Vector3(0f, Mathf.Sin(f) * halfCycleAmpY, 0f);
			vector += vector2;
		}
		if (InTargetPosition)
		{
			Position = vector;
			return;
		}
		TargetPosition = vector;
		if (EnterTargetSpeed < 2f)
		{
			EnterTargetSpeed = Mathf.Min(1f * (1f + deltaTime), 2f);
		}
		float num2 = Vector3.Distance(Position, TargetPosition);
		float num3 = deltaTime * EnterTargetSpeed;
		if (num3 > num2)
		{
			InTargetPosition = true;
			Position = TargetPosition;
		}
		else
		{
			Position = Vector3.Lerp(Position, TargetPosition, num3 / num2);
		}
	}

	private void LateUpdate()
	{
		transform.localPosition = Position;
	}
}
