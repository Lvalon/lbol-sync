using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;

namespace LBoL.EntityLib.Exhibits.Rare;

[UsedImplicitly]
public sealed class YuekuangQiang : Exhibit
{
	protected override void OnEnterBattle()
	{
		ReactBattleEvent(Battle.CardDiscarded, OnCardDiscarded);
	}

	private IEnumerable<BattleAction> OnCardDiscarded(CardEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Battle.Player.IsInTurn)
		{
			EnemyUnit randomAliveEnemy = Battle.RandomAliveEnemy;
			if (randomAliveEnemy != null)
			{
				NotifyActivating();
				yield return new DamageAction(Battle.Player, randomAliveEnemy, DamageInfo.Reaction(Value1), "ExhYuekuang");
			}
		}
	}
}
