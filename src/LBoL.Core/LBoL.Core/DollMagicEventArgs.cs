using LBoL.Core.Units;

namespace LBoL.Core;

public sealed class DollMagicEventArgs : GameEventArgs
{
	public Doll Doll { get; internal set; }

	public int Magic { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"{GameEventArgs.DebugString(Doll)} magic: {Magic}";
	}
}
