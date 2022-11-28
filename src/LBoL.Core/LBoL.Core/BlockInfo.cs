namespace LBoL.Core;

public struct BlockInfo
{
	public int Block { get; set; }

	public BlockShieldType Type { get; set; }

	public BlockInfo(int block, BlockShieldType type = BlockShieldType.Normal)
	{
		Block = block;
		Type = type;
	}
}
