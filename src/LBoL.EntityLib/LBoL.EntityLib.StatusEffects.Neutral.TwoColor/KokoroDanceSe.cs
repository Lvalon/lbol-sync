using System.Collections.Generic;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Neutral.TwoColor;

public sealed class KokoroDanceSe : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		foreach (EnemyUnit allAliveEnemy in Battle.AllAliveEnemies)
		{
			ReactOwnerEvent(allAliveEnemy.StatusEffectAdded, OnEnemyStatusEffectAdded);
		}
		HandleOwnerEvent(Battle.EnemySpawned, OnEnemySpawned);
	}

	private IEnumerable<BattleAction> OnEnemyStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (args.Effect.Type == StatusEffectType.Negative)
		{
			yield return new DamageAction(Battle.Player, args.Unit, DamageInfo.Reaction(Level), "假面");
		}
	}

	private void OnEnemySpawned(UnitEventArgs args)
	{
		ReactOwnerEvent(args.Unit.StatusEffectAdded, OnEnemyStatusEffectAdded);
	}
}
