using LBoL.Core.Units;

namespace LBoL.Core;

public sealed class DollTriggeredEventArgs : GameEventArgs
{
	public Doll Doll { get; internal set; }

	public bool Remove { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"{GameEventArgs.DebugString(Doll)} remove: {Remove}";
	}
}
