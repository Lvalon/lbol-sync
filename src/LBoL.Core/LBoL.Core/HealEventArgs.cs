using LBoL.Core.Units;

namespace LBoL.Core;

public class HealEventArgs : GameEventArgs
{
	public Unit Source { get; set; }

	public Unit Target { get; set; }

	public float Amount { get; set; }

	public HealType HealType { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"{GameEventArgs.DebugString(Source)} --- {Amount} --> {GameEventArgs.DebugString(Target)}";
	}
}
