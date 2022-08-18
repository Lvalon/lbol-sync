namespace LBoL.Core.Randoms;

public sealed class OwnerWeightTable
{
	public static readonly OwnerWeightTable Valid = new OwnerWeightTable(1f, 1f, 0f, 1f);

	public static readonly OwnerWeightTable OnlyPlayer = new OwnerWeightTable(1f, 0f, 0f, 0f);

	public static readonly OwnerWeightTable WithFriend = new OwnerWeightTable(1f, 1.5f, 0f, 0f);

	public static readonly OwnerWeightTable Hierarchy = new OwnerWeightTable(1f, 0.8f, 0f, 0.66f);

	public static readonly OwnerWeightTable OnlyExhibitOwner = new OwnerWeightTable(0f, 1f, 0f, 0f);

	public static readonly OwnerWeightTable OnlyOther = new OwnerWeightTable(0f, 0f, 1f, 0f);

	public static readonly OwnerWeightTable OnlyNeutral = new OwnerWeightTable(0f, 0f, 0f, 1f);

	public float Player { get; }

	public float ExhibitOwner { get; }

	public float Other { get; }

	public float Neutral { get; }

	public OwnerWeightTable(float player, float exhibitOwner, float other, float neutral)
	{
		Player = player;
		ExhibitOwner = exhibitOwner;
		Other = other;
		Neutral = neutral;
	}
}
