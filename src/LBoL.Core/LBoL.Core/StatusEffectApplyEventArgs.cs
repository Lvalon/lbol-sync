using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core;

public class StatusEffectApplyEventArgs : GameEventArgs
{
	public Unit Unit { get; set; }

	public StatusEffect Effect { get; set; }

	public int? Level { get; set; }

	public int? Duration { get; set; }

	public StatusEffectAddResult? AddResult { get; set; }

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
