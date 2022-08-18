using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class YinyangyuRed : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		DoubleShoot
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		if (RootIndex % 2 == 0)
		{
			Next = MoveType.Shoot;
			CountDown = 0;
		}
		else
		{
			Next = MoveType.DoubleShoot;
			CountDown = EnemyMoveRng.NextInt(2, 3);
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<AbsorbPower>(this, Power);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<AbsorbPower>(this, Power));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Shoot => AttackMove(GetMove(0), Gun1, Damage1), 
			MoveType.DoubleShoot => AttackMove(GetMove(1), Gun2, Damage2, 2), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.DoubleShoot;
			CountDown = EnemyMoveRng.NextInt(2, 3);
		}
		else
		{
			Next = MoveType.Shoot;
		}
	}
}
