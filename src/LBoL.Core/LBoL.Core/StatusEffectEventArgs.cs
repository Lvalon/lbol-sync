using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core;

public class StatusEffectEventArgs : GameEventArgs
{
	public Unit Unit { get; set; }

	public StatusEffect Effect { get; set; }

	protected override string GetBaseDebugString()
	{
		return GameEventArgs.DebugString(Effect) + " -> " + GameEventArgs.DebugString(Unit);
	}
}
