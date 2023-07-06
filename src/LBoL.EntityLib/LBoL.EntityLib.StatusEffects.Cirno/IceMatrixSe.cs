using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Cirno;

[UsedImplicitly]
public sealed class IceMatrixSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		HandleOwnerEvent(Battle.EnemySpawned, OnEnemySpawned);
		foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
		{
			ReactOwnerEvent(allAliveEnemy.StatusEffectAdding, OnEnemySeAdding);
		}
	}

	private void OnEnemySpawned(UnitEventArgs args)
	{
		ReactOwnerEvent(args.Unit.StatusEffectAdding, OnEnemySeAdding);
	}

	private IEnumerable<BattleAction> OnEnemySeAdding(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is Cold && !Battle.BattleShouldEnd && !args.IsCanceled && args.Unit.IsAlive)
		{
			NotifyActivating();
			yield return new ApplyStatusEffectAction<FrostArmor>(Owner, Level);
		}
	}
}
