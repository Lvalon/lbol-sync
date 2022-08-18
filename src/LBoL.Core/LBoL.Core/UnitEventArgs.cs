using LBoL.Core.Units;

namespace LBoL.Core;

public class UnitEventArgs : GameEventArgs
{
	public Unit Unit { get; set; }

	protected override string GetBaseDebugString()
	{
		return "Unit = " + GameEventArgs.DebugString(Unit);
	}
}
