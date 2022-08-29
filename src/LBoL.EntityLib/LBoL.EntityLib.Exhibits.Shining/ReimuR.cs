using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class ReimuR : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs arg)
	{
		NotifyActivating();
		if (!Battle.BattleShouldEnd)
		{
			yield return new ApplyStatusEffectAction<Firepower>(Owner, Value1);
		}
		yield return new HealAction(Owner, Owner, Value2);
	}
}
