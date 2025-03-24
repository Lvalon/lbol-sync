using LBoL.Core.Units;

namespace LBoL.Core;

public class DollMagicArgs : GameEventArgs
{
	public Doll Doll { get; set; }

	public int Magic { get; set; }

	protected override string GetBaseDebugString()
	{
		return $"Doll = {GameEventArgs.DebugString(Doll)}, Magic = {Magic}";
	}
}
