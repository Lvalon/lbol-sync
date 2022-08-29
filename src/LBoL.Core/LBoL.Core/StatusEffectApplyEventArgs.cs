using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core;

public class StatusEffectApplyEventArgs : GameEventArgs
{
	public Unit Unit { get; internal set; }

	public StatusEffect Effect { get; internal set; }

	public int? Level { get; set; }

	public int? Duration { get; set; }

	public int? Count { get; set; }

	public StatusEffectAddResult? AddResult { get; internal set; }

	public float OccupationTime { get; set; }

	protected override string GetBaseDebugString()
	{
		StatusEffectAddResult? addResult = AddResult;
		if (addResult.HasValue)
		{
			StatusEffectAddResult valueOrDefault = addResult.GetValueOrDefault();
			return $"{GameEventArgs.DebugString(Effect)} -> {GameEventArgs.DebugString(Unit)} (result: {valueOrDefault})";
		}
		return GameEventArgs.DebugString(Effect) + " -> " + GameEventArgs.DebugString(Unit);
	}
}
