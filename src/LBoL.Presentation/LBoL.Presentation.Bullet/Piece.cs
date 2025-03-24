using System.Collections.Generic;
using LBoL.ConfigData;
using UnityEngine;

namespace LBoL.Presentation.Bullet;

public class Piece
{
	public PieceConfig Config { get; }

	public int Id { get; }

	public bool Type { get; }

	public string ProjectileName { get; }

	public int ShootType { get; }

	public int ParentPiece { get; }

	public bool AddParentAngle { get; }

	public bool IsParentPieceType2 { get; set; }

	public bool IsParentPieceType3 { get; set; }

	public List<Piece> ChildPiecesType2 { get; } = new List<Piece>();

	public List<Piece> ChildPiecesType3 { get; } = new List<Piece>();

	public int FollowPiece { get; }

	public int ShootEnd { get; }

	public int HitAmount { get; }

	public float HitInterval { get; }

	public bool ZeroHitNotDie { get; }

	public int[][] Life { get; }

	public float[][] Scale { get; }

	public Vector3 VanishV3 { get; }

	public int[][] Color { get; }

	public int RootType { get; }

	public float[][] X { get; }

	public float[][] Y { get; }

	public float[][] Radius { get; }

	public float[][] RadiusA { get; }

	public int Aim { get; }

	public int StartTime { get; }

	public int GInterval { get; }

	public int Group { get; }

	public int[][] Way { get; }

	public float[][] GAngle { get; }

	public float[][] Range { get; }

	public float[][] StartSpeed { get; }

	public float[][] StartAcc { get; }

	public float[][] StartAccAngle { get; }

	public int[][][] EvStart { get; }

	public int[][][] EvDuration { get; }

	public float[][][] EvNumber { get; }

	public int[][] EvType { get; }

	public float LaserLastWave { get; }

	public bool LastWave { get; }

	public string LaunchSfx { get; }

	public string HitBodySfx { get; }

	public float HitAnimationSpeed { get; }

	public Piece(PieceConfig config)
	{
		Config = config;
		Id = config.Id;
		Type = config.Type;
		ProjectileName = config.Projectile;
		ShootType = config.ShootType;
		ShootEnd = config.ShootEnd;
		HitAmount = config.HitAmount;
		HitInterval = config.HitInterval;
		ZeroHitNotDie = config.ZeroHitNotDie;
		Life = config.Life;
		Scale = config.Scale;
		VanishV3 = config.VanishV3;
		Color = config.Color;
		RootType = config.RootType;
		ParentPiece = config.Id / 100 * 100 + config.ParentPiece;
		AddParentAngle = config.AddParentAngle;
		FollowPiece = config.FollowPiece;
		X = config.X;
		Y = config.Y;
		Radius = config.Radius;
		RadiusA = config.RadiusA;
		Way = config.Way;
		GAngle = config.GAngle;
		Range = config.Range;
		StartSpeed = config.StartSpeed;
		StartAcc = config.StartAcc;
		StartAccAngle = config.StartAccAngle;
		EvStart = config.EvStart;
		EvDuration = config.EvDuration;
		EvNumber = config.EvNumber;
		EvType = config.EvType;
		Aim = config.Aim;
		StartTime = config.StartTime;
		GInterval = config.GInterval;
		Group = config.Group;
		LaserLastWave = config.LaserLastWave;
		LastWave = config.LastWave;
		LaunchSfx = config.LaunchSfx;
		HitBodySfx = config.HitBodySfx;
		HitAnimationSpeed = config.HitAnimationSpeed;
	}
}
