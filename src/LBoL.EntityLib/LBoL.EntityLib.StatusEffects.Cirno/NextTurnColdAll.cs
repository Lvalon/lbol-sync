using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class NextTurnColdAll : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnStarting, OnOwnerTurnStarting);
	}

	private IEnumerable<BattleAction> OnOwnerTurnStarting(UnitEventArgs args)
	{
		foreach (EnemyUnit item in Battle.EnemyGroup.Where((EnemyUnit u) => u.IsAlive))
		{
			yield return new ApplyStatusEffectAction<Cold>(item);
		}
		yield return new RemoveStatusEffectAction(this);
	}
}
