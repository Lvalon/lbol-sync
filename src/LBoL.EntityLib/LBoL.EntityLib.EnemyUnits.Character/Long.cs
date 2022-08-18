using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Randoms;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Long : EnemyUnit
{
	private enum MoveType
	{
		AddCards,
		MultiShoot,
		DoubleShoot,
		ShootGraze,
		Spell
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.MultiShoot,
			45f
		},
		{
			MoveType.DoubleShoot,
			30f
		},
		{
			MoveType.ShootGraze,
			25f
		}
	};

	private MoveType Next { get; set; }

	private MoveType Last { get; set; }

	private MoveType SecondLast { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.MultiShoot;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield break;
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiShoot:
			yield return AttackMove(GetMove(1), Gun1, Damage1);
			break;
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(2), Gun2, Damage2);
			break;
		case MoveType.ShootGraze:
			yield return AttackMove(GetMove(3), Gun3, Damage3);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		case MoveType.AddCards:
		case MoveType.Spell:
			break;
		}
	}

	protected override void UpdateMoveCounters()
	{
		SecondLast = Last;
		Last = Next;
		Next = Last switch
		{
			MoveType.MultiShoot => (SecondLast == MoveType.MultiShoot) ? _pool.Without(MoveType.MultiShoot).Sample(EnemyMoveRng) : _pool.Sample(EnemyMoveRng), 
			MoveType.DoubleShoot => _pool.Without(MoveType.DoubleShoot).Sample(EnemyMoveRng), 
			MoveType.ShootGraze => _pool.Without(MoveType.ShootGraze).Sample(EnemyMoveRng), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
