using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class TempMagic : StatusEffect, IOpposing<TempMagicNegative>
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.DollValueGenerating, (DollValueArgs args) =>
		{
			args.Value += Level;
			args.AddModifier(this);
		});
		HandleOwnerEvent(unit.TurnEnded, (UnitEventArgs _) =>
		{
			React(new RemoveStatusEffectAction(this));
		});
	}

	public OpposeResult Oppose(TempMagicNegative other)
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
