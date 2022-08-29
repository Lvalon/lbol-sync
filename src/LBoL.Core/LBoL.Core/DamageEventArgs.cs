using LBoL.Core.Units;

namespace LBoL.Core;

public class DamageEventArgs : GameEventArgs
{
	public Unit Source { get; internal set; }

	public Unit Target { get; internal set; }

	public DamageInfo DamageInfo { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"{GameEventArgs.DebugString(Source)} --- {DamageInfo} --> {GameEventArgs.DebugString(Target)}";
	}
}
