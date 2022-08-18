namespace LBoL.Presentation.Bullet;

public class PieceModifier
{
	public int? HitAmount { get; }

	public float HitInterval { get; }

	public int Life { get; }

	public float Scale { get; }

	public int[][] Color { get; }

	public float[][] Radius { get; }

	public float[][] RadiusA { get; }

	public int StartTime { get; }

	public int GInterval { get; }

	public int Group { get; }

	public int[][] Way { get; }

	public float[][] GAngle { get; }

	public float[][] Range { get; }

	public float[][] StartSpeed { get; }

	public float[][] StartAcc { get; }

	public float[][] StartAccAngle { get; }

	public float PieceShakePower { get; }

	public PieceModifier(int? hitAmount)
	{
		HitAmount = hitAmount;
	}
}
