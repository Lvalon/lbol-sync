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
	public override string UnitEffectName => "ReimiChain";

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
			int count = Count - 1;
			Count = count;
			yield return PerformAction.Sfx("雷米线");
			if (Count <= 0)
			{
				NotifyActivating();
				EnemyUnit remi = (EnemyUnit)Owner;
				yield return new EnemyMoveAction(remi, remi.GetMove(1), closeMoveName: false);
				yield return PerformAction.Effect(remi, "ReimiCharge");
				yield return PerformAction.Sfx("雷米结束回合");
				yield return PerformAction.Animation(remi, "defend", 2f);
				yield return new RequestEndPlayerTurnAction();
				Count = Limit;
			}
		}
	}
}
