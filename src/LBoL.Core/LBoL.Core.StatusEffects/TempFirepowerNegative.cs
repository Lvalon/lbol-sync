using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class TempFirepowerNegative : StatusEffect, IOpposing<TempFirepower>
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(unit.DamageDealing, OnDamageDealing);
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

	private void OnDamageDealing(DamageDealingEventArgs args)
	{
		if (args.DamageInfo.DamageType == DamageType.Attack)
		{
			args.DamageInfo = args.DamageInfo.ReduceBy(Level);
			args.AddModifier(this);
		}
	}

	public OpposeResult Oppose(TempFirepower other)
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
