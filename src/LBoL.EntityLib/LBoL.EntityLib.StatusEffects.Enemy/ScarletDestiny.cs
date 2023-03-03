using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.StatusEffects.Enemy;

[UsedImplicitly]
public sealed class ScarletDestiny : StatusEffect
{
	protected override void OnAdded(Unit unit)
	{
		Count = Limit;
		HandleOwnerEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			Count = Limit;
		});
		ReactOwnerEvent(Battle.CardUsed, OnCardUsed);
	}

	private IEnumerable<BattleAction> OnCardUsed(CardUsingEventArgs args)
	{
		if (Battle.Player.IsInTurn)
		{
			if (Count > 1)
			{
				int count = Count - 1;
				Count = count;
				yield break;
			}
			NotifyActivating();
			EnemyUnit enemy = (EnemyUnit)Owner;
			yield return new EnemyMoveAction(enemy, enemy.GetMove(1), closeMoveName: false);
			yield return PerformAction.Animation(enemy, "SKill1", 0.5f);
			yield return new RequestEndPlayerTurnAction();
			Count = Limit;
		}
	}
}
