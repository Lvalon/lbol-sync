using System;
using System.Collections.Generic;
using UnityEngine;

namespace LBoL.Presentation.Bullet;

public class Launcher
{
	public Gun Gun { get; }

	public Piece Piece { get; }

	public Launcher ParentLauncher { get; }

	public Projectile Projectile { get; set; }

	public bool Active { get; set; }

	public Vector2 V2 { get; set; }

	public int Delay { get; }

	public int Tick { get; set; }

	public float Angle { get; set; }

	public float Speed { get; }

	public float SpeedAcc { get; }

	public float AccAngle { get; }

	public int GroupIndex { get; }

	public int WayIndex { get; }

	public List<BulletEvent> BulletEvents { get; }

	public Vector2 DeathPositionV2 { get; set; }

	public float DeathAngle { get; set; }

	public int Color { get; set; }

	public int Aim { get; set; }

	public float Scale { get; set; }

	public int LifeTime { get; set; }

	public Launcher(Gun gun, Piece piece, Launcher parentLauncher, Vector2 v2, int delay, float speed, float angle, float startAcc, float startAccAngle, int groupIndex, int wayIndex, int color, int aim, float scale, int lifeTime)
	{
		Gun = gun;
		Piece = piece;
		ParentLauncher = parentLauncher;
		Active = true;
		V2 = v2;
		Delay = delay;
		Speed = speed;
		Angle = angle;
		SpeedAcc = startAcc;
		AccAngle = startAccAngle;
		GroupIndex = groupIndex;
		WayIndex = wayIndex;
		Color = color;
		BulletEvents = new List<BulletEvent>();
		for (int i = 0; i < Piece.EvStart.Length; i++)
		{
			BulletEvent item = new BulletEvent(EvTimeArrayCalcu(Piece.EvStart[i], groupIndex, wayIndex), EvTimeArrayCalcu(Piece.EvDuration[i], groupIndex, wayIndex), Piece.EvNumber[i], Piece.EvType[i]);
			BulletEvents.Add(item);
		}
		Tick = Delay;
		Aim = aim;
		Scale = scale;
		LifeTime = lifeTime;
	}

	private static int EvTimeArrayCalcu(int[][] ps, int groupID, int wayID)
	{
		return ps.Length switch
		{
			0 => 0, 
			1 => RandomDataCalcu(ps[0]), 
			2 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * groupID, 
			3 => RandomDataCalcu(ps[0]) + RandomDataCalcu(ps[1]) * groupID + RandomDataCalcu(ps[2]) * wayID, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private static int RandomDataCalcu(int[] ps)
	{
		return ps.Length switch
		{
			0 => 0, 
			1 => ps[0], 
			2 => ps[0] + UnityEngine.Random.Range(-ps[1], ps[1] + 1), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
