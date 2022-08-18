using LBoL.Base;

namespace LBoL.Core;

public class ManaConvertingEventArgs : GameEventArgs
{
	public ManaGroup Input { get; set; }

	public ManaGroup Output { get; set; }

	public bool AllowPartial { get; set; }

	protected override string GetBaseDebugString()
	{
		if (!AllowPartial)
		{
			return $"Mana [{Input}] => [{Output}]";
		}
		return $"Mana [{Input}] (up-to) => [{Output}]";
	}
}
