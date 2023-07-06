using JetBrains.Annotations;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class Control : StatusEffect, IOpposing<ControlNegative>
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.DollValueGenerating, (DollValueArgs args) =>
		{
			args.Value += Level;
			args.AddModifier(this);
		});
	}

	public OpposeResult Oppose(ControlNegative other)
	{
		if (Level < other.Level)
		{
			other.Level -= Level;
			return OpposeResult.KeepOther;
		}
		if (Level == other.Level)
		{
			return OpposeResult.Neutralize;
		}
		Level -= other.Level;
		return OpposeResult.KeepSelf;
	}
}
