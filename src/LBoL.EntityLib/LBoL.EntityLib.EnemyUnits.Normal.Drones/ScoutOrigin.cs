using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Drones;

[UsedImplicitly]
public abstract class ScoutOrigin : Drone
{
	private enum MoveType
	{
		Shoot,
		Defend,
		LockOn,
		Stun
	}

	private bool _forceDefendWithTerminator = true;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.Shoot,
			3f
		},
		MoveType.Defend
	};

	private MoveType Last { get; set; }

	private MoveType Next { get; set; }

	protected override void EnterBattle()
	{
		bool flag = AllAliveEnemies.OfType<ScoutOrigin>().All((ScoutOrigin enemy) => enemy.RootIndex <= RootIndex);
		Next = (flag ? MoveType.LockOn : MoveType.Shoot);
	}

	protected override void Stun()
	{
		Next = MoveType.Stun;
		UpdateTurnMoves();
	}

	private IEnumerable<BattleAction> LockOn()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		yield return PerformAction.Effect(this, "CameraFlash");
		foreach (BattleAction item in NegativeActions(null, typeof(LockedOn), Power, null, startAutoDecreasing: false))
		{
			yield return item;
		}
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
		case MoveType.LockOn:
			yield return new SimpleEnemyMove(Intention.NegativeEffect(), LockOn());
			yield return AddCardMove(null, typeof(Xuanguang));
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
		if (CountDown <= 0)
		{
			Next = MoveType.LockOn;
		}
		else if (AllAliveEnemies.Any((EnemyUnit enemy) => enemy is Terminator) && _forceDefendWithTerminator)
		{
			Next = MoveType.Defend;
			_forceDefendWithTerminator = false;
		}
		else
		{
			Next = _pool.Without(Last).Sample(EnemyMoveRng);
		}
	}
}
