using System;
using UnityEngine;

namespace LBoL.Presentation.Effect;

public class RinOrb : EffectBullet
{
	public Vector3 center = new Vector3(0f, 0.5f, 0f);

	public float orbitRadius = 1.2f;

	public float cycleTime = 4f;

	public float halfCycleAmpY;

	public float tilt = 45f;

	public float phase;

	public float orbitAngleOffset;

	public bool clockwise;

	public float OrbitAnglePerSecond = 3f;

	private float _angle;

	private float _orbitAngle;

	public static RinOrb CreateRinOrb(string effectName, int orbitIndex)
	{
		RinOrb rinOrb = orbitIndex switch
		{
			1 => new RinOrb
			{
				orbitAngleOffset = 180f,
				phase = (float)Math.PI / 3f
			}, 
			2 => new RinOrb
			{
				center = new Vector3(0f, 1f, 0f),
				orbitRadius = 1f,
				tilt = 0f,
				halfCycleAmpY = 0.2f,
				phase = (float)Math.PI * 2f / 3f
			}, 
			_ => new RinOrb(), 
		};
		rinOrb.EffectName = effectName;
		return rinOrb;
	}

	public override void Calculation()
	{
		_orbitAngle = Time * OrbitAnglePerSecond + orbitAngleOffset;
		_angle = Time / cycleTime * 2f * (float)Math.PI + phase;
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
			float num = Time / cycleTime;
			float f = (num - (float)Mathf.FloorToInt(num)) * 4f * (float)Math.PI;
			Vector3 vector2 = new Vector3(0f, Mathf.Sin(f) * halfCycleAmpY, 0f);
			vector += vector2;
		}
		Position = vector;
	}
}
