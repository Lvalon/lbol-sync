using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Reimu;

[UsedImplicitly]
public sealed class DoubleLianhuadieSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		ReactOwnerEvent(Battle.Player.BlockShieldGained, OnBlockShieldGained);
	}

	private IEnumerable<BattleAction> OnBlockShieldGained(BlockShieldEventArgs args)
	{
		EnemyUnit target = Battle.RandomAliveEnemy;
		if (target != null && (args.Block > 0f || args.Shield > 0f))
		{
			yield return PerformAction.Effect(target, "DoubleLianhuadieHit", 0f, "DoubleLianhuadie");
			yield return new DamageAction(Battle.Player, target, DamageInfo.Reaction(Level));
		}
	}
}
