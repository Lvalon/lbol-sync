using LBoL.Core.Units;

namespace LBoL.Core;

public class BlockShieldEventArgs : GameEventArgs
{
	public Unit Source { get; internal set; }

	public Unit Target { get; internal set; }

	public float Block { get; set; }

	public float Shield { get; set; }

	public bool HasBlock { get; set; }

	public bool HasShield { get; set; }

	public BlockShieldType Type { get; set; }

	protected override string GetBaseDebugString()
	{
		if (Type != BlockShieldType.Unspecified)
		{
			return $"{GameEventArgs.DebugString(Source)} --- {{B: {Block}, S: {Shield}, Type: {Type}}} --> {GameEventArgs.DebugString(Target)}";
		}
		return $"{GameEventArgs.DebugString(Source)} --- {{B: {Block}, S: {Shield}}} --> {GameEventArgs.DebugString(Target)}";
	}
}
