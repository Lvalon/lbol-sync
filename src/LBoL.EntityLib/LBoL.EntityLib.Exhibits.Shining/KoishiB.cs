using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Shining;

[UsedImplicitly]
public sealed class KoishiB : ShiningExhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs args)
	{
		EnemyType enemyType = Battle.EnemyGroup.EnemyType;
		if (enemyType == EnemyType.Elite || enemyType == EnemyType.Boss)
		{
			NotifyActivating();
			yield return new CastBlockShieldAction(Owner, 0, Value1, BlockShieldType.Direct, cast: false);
		}
	}
}
