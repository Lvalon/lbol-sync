using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEngine;

namespace LBoL.ConfigData;

public sealed class PieceConfig
{
	private static PieceConfig[] _data = Array.Empty<PieceConfig>();

	private static Dictionary<int, PieceConfig> _IdTable = _data.ToDictionary((PieceConfig elem) => elem.Id);

	public int Id { get; private set; }

	public bool Type { get; private set; }

	public string Projectile { get; private set; }

	public int ShootType { get; private set; }

	public int ParentPiece { get; private set; }

	public bool AddParentAngle { get; private set; }

	public bool LastWave { get; private set; }

	public int FollowPiece { get; private set; }

	public int ShootEnd { get; private set; }

	public int HitAmount { get; private set; }

	public int HitInterval { get; private set; }

	public bool ZeroHitNotDie { get; private set; }

	public float[][] Scale { get; private set; }

	public int[][] Color { get; private set; }

	public int RootType { get; private set; }

	public float[][] X { get; private set; }

	public float[][] Y { get; private set; }

	public float[][] Radius { get; private set; }

	public float[][] RadiusA { get; private set; }

	public int Aim { get; private set; }

	public int StartTime { get; private set; }

	public int GInterval { get; private set; }

	public int Group { get; private set; }

	public int[][] Way { get; private set; }

	public float[][] GAngle { get; private set; }

	public float[][] Range { get; private set; }

	public int[][] Life { get; private set; }

	public int LaserLastWave { get; private set; }

	public float[][] StartSpeed { get; private set; }

	public float[][] StartAcc { get; private set; }

	public float[][] StartAccAngle { get; private set; }

	public int[][][] EvStart { get; private set; }

	public int[][][] EvDuration { get; private set; }

	public float[][][] EvNumber { get; private set; }

	public int[][] EvType { get; private set; }

	public Vector3 VanishV3 { get; private set; }

	public string LaunchSfx { get; private set; }

	public string HitBodySfx { get; private set; }

	public float HitAnimationSpeed { get; private set; }

	private PieceConfig(int Id, bool Type, string Projectile, int ShootType, int ParentPiece, bool AddParentAngle, bool LastWave, int FollowPiece, int ShootEnd, int HitAmount, int HitInterval, bool ZeroHitNotDie, float[][] Scale, int[][] Color, int RootType, float[][] X, float[][] Y, float[][] Radius, float[][] RadiusA, int Aim, int StartTime, int GInterval, int Group, int[][] Way, float[][] GAngle, float[][] Range, int[][] Life, int LaserLastWave, float[][] StartSpeed, float[][] StartAcc, float[][] StartAccAngle, int[][][] EvStart, int[][][] EvDuration, float[][][] EvNumber, int[][] EvType, Vector3 VanishV3, string LaunchSfx, string HitBodySfx, float HitAnimationSpeed)
	{
		this.Id = Id;
		this.Type = Type;
		this.Projectile = Projectile;
		this.ShootType = ShootType;
		this.ParentPiece = ParentPiece;
		this.AddParentAngle = AddParentAngle;
		this.LastWave = LastWave;
		this.FollowPiece = FollowPiece;
		this.ShootEnd = ShootEnd;
		this.HitAmount = HitAmount;
		this.HitInterval = HitInterval;
		this.ZeroHitNotDie = ZeroHitNotDie;
		this.Scale = Scale;
		this.Color = Color;
		this.RootType = RootType;
		this.X = X;
		this.Y = Y;
		this.Radius = Radius;
		this.RadiusA = RadiusA;
		this.Aim = Aim;
		this.StartTime = StartTime;
		this.GInterval = GInterval;
		this.Group = Group;
		this.Way = Way;
		this.GAngle = GAngle;
		this.Range = Range;
		this.Life = Life;
		this.LaserLastWave = LaserLastWave;
		this.StartSpeed = StartSpeed;
		this.StartAcc = StartAcc;
		this.StartAccAngle = StartAccAngle;
		this.EvStart = EvStart;
		this.EvDuration = EvDuration;
		this.EvNumber = EvNumber;
		this.EvType = EvType;
		this.VanishV3 = VanishV3;
		this.LaunchSfx = LaunchSfx;
		this.HitBodySfx = HitBodySfx;
		this.HitAnimationSpeed = HitAnimationSpeed;
	}

	public static IReadOnlyList<PieceConfig> AllConfig()
	{
		ConfigDataManager.Initialize();
		return Array.AsReadOnly(_data);
	}

	public static PieceConfig FromId(int Id)
	{
		ConfigDataManager.Initialize();
		PieceConfig value;
		return (!_IdTable.TryGetValue(Id, out value)) ? null : value;
	}

	public override string ToString()
	{
		return "{PieceConfig Id=" + ConfigDataManager.System_Int32.ToString(Id) + ", Type=" + ConfigDataManager.System_Boolean.ToString(Type) + ", Projectile=" + ConfigDataManager.System_String.ToString(Projectile) + ", ShootType=" + ConfigDataManager.System_Int32.ToString(ShootType) + ", ParentPiece=" + ConfigDataManager.System_Int32.ToString(ParentPiece) + ", AddParentAngle=" + ConfigDataManager.System_Boolean.ToString(AddParentAngle) + ", LastWave=" + ConfigDataManager.System_Boolean.ToString(LastWave) + ", FollowPiece=" + ConfigDataManager.System_Int32.ToString(FollowPiece) + ", ShootEnd=" + ConfigDataManager.System_Int32.ToString(ShootEnd) + ", HitAmount=" + ConfigDataManager.System_Int32.ToString(HitAmount) + ", HitInterval=" + ConfigDataManager.System_Int32.ToString(HitInterval) + ", ZeroHitNotDie=" + ConfigDataManager.System_Boolean.ToString(ZeroHitNotDie) + ", Scale=[" + string.Join(", ", Scale.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], Color=[" + string.Join(", ", Color.Select((int[] v2) => "[" + string.Join(", ", v2.Select((int num) => ConfigDataManager.System_Int32.ToString(num))) + "]")) + "], RootType=" + ConfigDataManager.System_Int32.ToString(RootType) + ", X=[" + string.Join(", ", X.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], Y=[" + string.Join(", ", Y.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], Radius=[" + string.Join(", ", Radius.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], RadiusA=[" + string.Join(", ", RadiusA.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], Aim=" + ConfigDataManager.System_Int32.ToString(Aim) + ", StartTime=" + ConfigDataManager.System_Int32.ToString(StartTime) + ", GInterval=" + ConfigDataManager.System_Int32.ToString(GInterval) + ", Group=" + ConfigDataManager.System_Int32.ToString(Group) + ", Way=[" + string.Join(", ", Way.Select((int[] v2) => "[" + string.Join(", ", v2.Select((int num) => ConfigDataManager.System_Int32.ToString(num))) + "]")) + "], GAngle=[" + string.Join(", ", GAngle.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], Range=[" + string.Join(", ", Range.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], Life=[" + string.Join(", ", Life.Select((int[] v2) => "[" + string.Join(", ", v2.Select((int num) => ConfigDataManager.System_Int32.ToString(num))) + "]")) + "], LaserLastWave=" + ConfigDataManager.System_Int32.ToString(LaserLastWave) + ", StartSpeed=[" + string.Join(", ", StartSpeed.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], StartAcc=[" + string.Join(", ", StartAcc.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], StartAccAngle=[" + string.Join(", ", StartAccAngle.Select((float[] v2) => "[" + string.Join(", ", v2.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "], EvStart=[" + string.Join(", ", EvStart.Select((int[][] v3) => "[" + string.Join(", ", v3.Select((int[] source) => "[" + string.Join(", ", source.Select((int num) => ConfigDataManager.System_Int32.ToString(num))) + "]")) + "]")) + "], EvDuration=[" + string.Join(", ", EvDuration.Select((int[][] v3) => "[" + string.Join(", ", v3.Select((int[] source) => "[" + string.Join(", ", source.Select((int num) => ConfigDataManager.System_Int32.ToString(num))) + "]")) + "]")) + "], EvNumber=[" + string.Join(", ", EvNumber.Select((float[][] v3) => "[" + string.Join(", ", v3.Select((float[] source) => "[" + string.Join(", ", source.Select((float num) => ConfigDataManager.System_Single.ToString(num))) + "]")) + "]")) + "], EvType=[" + string.Join(", ", EvType.Select((int[] v2) => "[" + string.Join(", ", v2.Select((int num) => ConfigDataManager.System_Int32.ToString(num))) + "]")) + "], VanishV3=" + ConfigDataManager.UnityEngine_Vector3.ToString(VanishV3) + ", LaunchSfx=" + ConfigDataManager.System_String.ToString(LaunchSfx) + ", HitBodySfx=" + ConfigDataManager.System_String.ToString(HitBodySfx) + ", HitAnimationSpeed=" + ConfigDataManager.System_Single.ToString(HitAnimationSpeed) + "}";
	}

	private static void Load(byte[] bytes)
	{
		using BinaryReader binaryReader = new BinaryReader(new MemoryStream(bytes));
		PieceConfig[] array = new PieceConfig[binaryReader.ReadInt32()];
		for (int i = 0; i < array.Length; i++)
		{
			array[i] = new PieceConfig(ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Boolean.ReadFrom(binaryReader), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Int32.ReadFrom(reader))), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Int32.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Int32.ReadFrom(reader))), ConfigDataManager.System_Int32.ReadFrom(binaryReader), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Single.ReadFrom(reader))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r3) => ConfigDataManager.ReadArray(r3, (BinaryReader reader) => ConfigDataManager.ReadArray(reader, (BinaryReader reader2) => ConfigDataManager.System_Int32.ReadFrom(reader2)))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r3) => ConfigDataManager.ReadArray(r3, (BinaryReader reader) => ConfigDataManager.ReadArray(reader, (BinaryReader reader2) => ConfigDataManager.System_Int32.ReadFrom(reader2)))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r3) => ConfigDataManager.ReadArray(r3, (BinaryReader reader) => ConfigDataManager.ReadArray(reader, (BinaryReader reader2) => ConfigDataManager.System_Single.ReadFrom(reader2)))), ConfigDataManager.ReadArray(binaryReader, (BinaryReader r2) => ConfigDataManager.ReadArray(r2, (BinaryReader reader) => ConfigDataManager.System_Int32.ReadFrom(reader))), ConfigDataManager.UnityEngine_Vector3.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_String.ReadFrom(binaryReader), ConfigDataManager.System_Single.ReadFrom(binaryReader));
		}
		_data = array;
		_IdTable = _data.ToDictionary((PieceConfig elem) => elem.Id);
	}

	internal static void Reload()
	{
		TextAsset textAsset = Resources.Load<TextAsset>("ConfigData/PieceConfig");
		if (textAsset != null)
		{
			try
			{
				Load(textAsset.bytes);
			}
			catch (Exception ex)
			{
				Debug.LogError($"Failed to load PieceConfig data: {ex.Message}, try reimport config data");
			}
			Resources.UnloadAsset(textAsset);
		}
		else
		{
			Debug.LogError("Cannot load config data of 'PieceConfig', please reimport config data");
		}
	}
}
