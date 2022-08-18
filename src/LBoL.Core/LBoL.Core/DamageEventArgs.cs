using LBoL.Core.Units;

namespace LBoL.Core;

public class DamageEventArgs : GameEventArgs
{
	public Unit Source { get; set; }

	public Unit Target { get; set; }

	public DamageInfo DamageInfo { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"{GameEventArgs.DebugString(Source)} --- {DamageInfo} --> {GameEventArgs.DebugString(Target)}";
	}
}
