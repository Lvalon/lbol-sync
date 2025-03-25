using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;

namespace LBoL.EntityLib.Exhibits.Common;

[UsedImplicitly]
public sealed class Tnt : Exhibit
{
	protected override void OnEnterBattle()
	{
		Counter = Value1;
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
		HandleBattleEvent(Battle.Player.TurnEnded, (UnitEventArgs _) =>
		{
			if (Counter == 0)
			{
				Blackout = true;
			}
		});
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(GameEventArgs args)
	{
		if (!Battle.BattleShouldEnd && Counter > 0)
		{
			int counter = Counter - 1;
			Counter = counter;
			if (Counter == 1)
			{
				Active = true;
			}
			if (Counter == 0)
			{
				NotifyActivating();
				yield return new DamageAction(Owner, Battle.EnemyGroup.Alives, DamageInfo.Reaction(Value2), "ExhTNT");
				Active = false;
			}
		}
	}

	protected override void OnLeaveBattle()
	{
		Active = false;
		Blackout = false;
	}
}
