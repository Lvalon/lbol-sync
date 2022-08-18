using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class WhiteFairy : EnemyUnit
{
	private enum MoveType
	{
		ShootAndDefend,
		DoubleShoot,
		DefendAndBuff
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		MoveType.ShootAndDefend,
		MoveType.DoubleShoot
	};

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		EnterBattle();
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		EnterBattle();
		if (spawner is Clownpiece)
		{
			React(new ApplyStatusEffectAction<Lunatic>(this));
		}
	}

	private void EnterBattle()
	{
		Next = ((RootIndex % 2 == 0) ? MoveType.DoubleShoot : MoveType.ShootAndDefend);
		CountDown = ((RootIndex % 2 == 0) ? 3 : 2);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		if (!HasStatusEffect<Lunatic>())
		{
			switch (Next)
			{
			case MoveType.ShootAndDefend:
				yield return AttackMove(GetMove(0), Gun1, Damage1);
				yield return DefendMove(this, null, Defend, 0, 0, cast: false);
				break;
			case MoveType.DoubleShoot:
				yield return AttackMove(GetMove(1), Gun2, Damage2, 2);
				break;
			case MoveType.DefendAndBuff:
				yield return DefendMove(this, GetMove(2), Defend);
				yield return PositiveMove(null, typeof(Firepower), Power);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		else
		{
			switch (Next)
			{
			case MoveType.ShootAndDefend:
				yield return AttackMove(GetMove(0), Gun3, Damage1);
				yield return DefendMove(this, null, 0, Defend, 0, cast: false);
				break;
			case MoveType.DoubleShoot:
				yield return AttackMove(GetMove(1), Gun4, Damage2, 2);
				break;
			case MoveType.DefendAndBuff:
				yield return DefendMove(this, GetMove(2), 0, Defend);
				yield return PositiveMove(null, typeof(Firepower), Power);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.DefendAndBuff;
			CountDown = EnemyMoveRng.NextInt(4, 5);
			return;
		}
		Next = Next switch
		{
			MoveType.DoubleShoot => MoveType.ShootAndDefend, 
			MoveType.ShootAndDefend => MoveType.DoubleShoot, 
			MoveType.DefendAndBuff => _pool.Sample(EnemyMoveRng), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
