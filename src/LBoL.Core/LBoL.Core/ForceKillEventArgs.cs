using LBoL.Core.Units;

namespace LBoL.Core;

public class ForceKillEventArgs : GameEventArgs
{
	public Unit Source { get; set; }

	public Unit Target { get; set; }

	protected override string GetBaseDebugString()
	{
		return GameEventArgs.DebugString(Source) + " -> " + GameEventArgs.DebugString(Target);
	}
}
