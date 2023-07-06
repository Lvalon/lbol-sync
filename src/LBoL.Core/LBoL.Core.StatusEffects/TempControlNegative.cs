using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class TempControlNegative : StatusEffect, IOpposing<TempControl>
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Owner.DollValueGenerating, (DollValueArgs args) =>
		{
			args.Value -= Level;
			args.AddModifier(this);
		});
		if (unit is PlayerUnit)
		{
			HandleOwnerEvent(unit.TurnEnded, (UnitEventArgs _) =>
			{
				React(new RemoveStatusEffectAction(this));
			});
			return;
		}
		HandleOwnerEvent(unit.TurnEnded, (UnitEventArgs _) =>
		{
			if (unit.HasStatusEffect<ExtraTurn>())
			{
				React(new RemoveStatusEffectAction(this));
			}
		});
		HandleOwnerEvent(Battle.RoundEnded, (GameEventArgs _) =>
		{
			React(new RemoveStatusEffectAction(this));
		});
	}

	public OpposeResult Oppose(TempControl other)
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
