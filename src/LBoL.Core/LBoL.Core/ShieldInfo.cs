namespace LBoL.Core;

public struct ShieldInfo
{
	public int Shield { get; set; }

	public BlockShieldType Type { get; set; }

	public ShieldInfo(int shield, BlockShieldType type = BlockShieldType.Normal)
	{
		Shield = shield;
		Type = type;
	}
}
