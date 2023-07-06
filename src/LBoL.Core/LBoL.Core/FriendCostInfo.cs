namespace LBoL.Core;

public struct FriendCostInfo(int cost, FriendCostType costType)
{
	public int Cost { get; set; } = cost;

	public FriendCostType CostType { get; set; } = costType;
}
