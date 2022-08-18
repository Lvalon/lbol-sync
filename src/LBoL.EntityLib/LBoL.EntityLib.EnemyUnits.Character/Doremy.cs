using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Randoms;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Doremy : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		Laser,
		Defend
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.Shoot,
			45f
		},
		{
			MoveType.Laser,
			30f
		},
		{
			MoveType.Defend,
			25f
		}
	};

	private MoveType Next { get; set; }

	private MoveType Last { get; set; }

	private MoveType SecondLast { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Shoot;
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Shoot => AttackMove(GetMove(0), "SimpleEnemy1", Damage1), 
			MoveType.Laser => AttackMove(GetMove(1), "SimpleEnemy1", Damage2), 
			MoveType.Defend => DefendMove(this, GetMove(2), Defend), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	protected override void UpdateMoveCounters()
	{
		SecondLast = Last;
		Last = Next;
		Next = Last switch
		{
			MoveType.Shoot => (SecondLast == MoveType.Shoot) ? _pool.Without(MoveType.Shoot).Sample(EnemyMoveRng) : _pool.Sample(EnemyMoveRng), 
			MoveType.Laser => _pool.Without(MoveType.Laser).Sample(EnemyMoveRng), 
			MoveType.Defend => _pool.Without(MoveType.Defend).Sample(EnemyMoveRng), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
