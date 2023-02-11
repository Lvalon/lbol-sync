using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Drones;

[UsedImplicitly]
public abstract class PurifierOrigin : Drone
{
	private enum MoveType
	{
		Shoot,
		Defend,
		Purify,
		Stun
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.Shoot,
			2f
		},
		MoveType.Defend
	};

	private MoveType Last { get; set; }

	private MoveType Next { get; set; }

	protected override void EnterBattle()
	{
		Next = ((RootIndex % 2 != 0) ? MoveType.Purify : MoveType.Shoot);
	}

	protected override void Stun()
	{
		Next = MoveType.Stun;
		UpdateTurnMoves();
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Shoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 2);
			break;
		case MoveType.Defend:
			yield return DefendMove(this, GetMove(1), Defend, Defend);
			break;
		case MoveType.Purify:
			yield return AttackMove(GetMove(2), Gun2, Damage2);
			yield return NegativeMove(null, typeof(TurnStartPurify), Power);
			CountDown = EnemyMoveRng.NextInt(2, 3);
			break;
		case MoveType.Stun:
			yield return new SimpleEnemyMove(Intention.Stun(), PerformActions(GetMove(3), PerformAction.Animation(this, "defend", 0.5f)));
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		if (HasStatusEffect<Emi>())
		{
			Next = MoveType.Stun;
			return;
		}
		int countDown = CountDown - 1;
		CountDown = countDown;
		Last = Next;
		Next = ((CountDown <= 0) ? MoveType.Purify : _pool.Without(Last).Sample(EnemyMoveRng));
	}
}
