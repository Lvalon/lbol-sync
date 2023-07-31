using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Basic;

public sealed class Drowning : StatusEffect
{
	public override string UnitEffectName => "DrowningLoop";

	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Owner.TurnEnded, OnOwnerTurnEnded);
	}

	private IEnumerable<BattleAction> OnOwnerTurnEnded(UnitEventArgs args)
	{
		if (Owner != null && !Battle.BattleShouldEnd)
		{
			NotifyActivating();
			yield return DamageAction.Reaction(Owner, Level, (Level >= 15) ? "溺水BuffB" : "溺水BuffA");
		}
	}
}
