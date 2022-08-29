using System;
using System.Collections.Generic;
using System.Linq;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.Core.Battle.BattleActions;

public class EscapeAction : EventBattleAction<UnitEventArgs>
{
	public EscapeAction(Unit unit)
	{
		if (!(unit is EnemyUnit))
		{
			throw new InvalidOperationException("Cannot let non-enemy unit " + unit.DebugName + " escape");
		}
		Args = new UnitEventArgs
		{
			Unit = unit,
			CanCancel = false
		};
	}

	internal override IEnumerable<Phase> GetPhases()
	{
		yield return CreatePhase("Escaping", () =>
		{
			Args.Unit.Escaping.Execute(Args);
		});
		yield return CreatePhase("Main", () =>
		{
			Args.CanCancel = false;
			Battle.Escape((EnemyUnit)Args.Unit);
		}, hasViewer: true);
		yield return CreatePhase("Escaped", () =>
		{
			Args.Unit.Escaped.Execute(Args);
			Battle.EnemyEscaped.Execute(Args);
		});
		yield return CreatePhase("ClearEffects", () =>
		{
			foreach (StatusEffect item in Args.Unit.StatusEffects.ToList())
			{
				React(new RemoveStatusEffectAction(item), null, ActionCause.None);
			}
		});
	}
}
