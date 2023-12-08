using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Yiji : EnemyUnit
{
	protected override void OnEnterBattle(BattleController battle)
	{
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		Yiji target = this;
		int? limit = 4;
		yield return new ApplyStatusEffectAction<BossAct>(target, null, null, null, limit, 1f);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return AttackMove(GetMove(0), "EKoishiShoot2", 10 + TurnCounter, 2);
	}
}
