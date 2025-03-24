using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using UnityEngine;

namespace LBoL.Core.StatusEffects;

[UsedImplicitly]
public sealed class EnemyLockedOn : StatusEffect
{
	public bool StartAutoDecreasing { get; set; }

	protected override void OnAdded(Unit unit)
	{
		if (unit is PlayerUnit)
		{
			Debug.LogWarning(DebugName + " should not add to player.");
		}
		StartAutoDecreasing = Limit != 0;
		ReactOwnerEvent(Battle.AllEnemyTurnEnded, OnAllEnemyTurnEnded);
		ReactOwnerEvent(Owner.Dying, OnOwnerDying);
	}

	private IEnumerable<BattleAction> OnAllEnemyTurnEnded(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			NotifyActivating();
			PlayerUnit player = Battle.Player;
			int? level = Level;
			bool startAutoDecreasing = StartAutoDecreasing;
			yield return new ApplyStatusEffectAction<LockedOn>(player, level, null, null, null, 0f, startAutoDecreasing);
			yield return new RemoveStatusEffectAction(this);
		}
	}

	private IEnumerable<BattleAction> OnOwnerDying(DieEventArgs args)
	{
		if (!Battle.BattleShouldEnd)
		{
			EnemyUnit lastAliveEnemy = Battle.LastAliveEnemy;
			if (lastAliveEnemy != null && lastAliveEnemy != Owner)
			{
				int? level = Level;
				int? limit = (StartAutoDecreasing ? 1 : 0);
				yield return new ApplyStatusEffectAction<EnemyLockedOn>(lastAliveEnemy, level, null, null, limit);
			}
		}
	}
}
