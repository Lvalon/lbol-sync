using System.Collections.Generic;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.EntityLib.StatusEffects.Enemy;

public sealed class DeathVulnerable : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		if (!(unit is EnemyUnit))
		{
			Debug.LogError("Cannot add DeathVulnerable to " + unit.GetType().Name);
		}
		ReactOwnerEvent(Owner.Dying, OnDying);
	}

	private IEnumerable<BattleAction> OnDying(DieEventArgs args)
	{
		NotifyActivating();
		PlayerUnit player = Battle.Player;
		int? duration = Level;
		yield return new ApplyStatusEffectAction<Vulnerable>(player, null, duration);
	}
}
