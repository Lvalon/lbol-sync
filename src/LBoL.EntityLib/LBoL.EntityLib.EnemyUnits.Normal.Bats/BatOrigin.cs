using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.EnemyUnits.Normal.Bats;

[UsedImplicitly]
public abstract class BatOrigin : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		DoubleShoot,
		Defend,
		LockOn
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		MoveType.Shoot,
		MoveType.DoubleShoot,
		{
			MoveType.Defend,
			0.5f
		}
	};

	private MoveType Last { get; set; }

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		if (AllAliveEnemies.OfType<BatOrigin>().All((BatOrigin enemy) => enemy.RootIndex <= RootIndex))
		{
			Next = MoveType.LockOn;
			Last = MoveType.Defend;
		}
		else
		{
			Next = ((RootIndex % 2 != 0) ? MoveType.DoubleShoot : MoveType.Shoot);
			Last = Next;
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	protected virtual IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<Vampire>(this);
		yield return new ApplyStatusEffectAction<Graze>(this, Count1);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<Vampire>(this));
		React(new ApplyStatusEffectAction<Graze>(this, Count1));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		IEnemyMove enemyMove;
		switch (Next)
		{
		case MoveType.Shoot:
			enemyMove = AttackMove(GetMove(0), Gun1, Damage1);
			break;
		case MoveType.DoubleShoot:
			enemyMove = AttackMove(GetMove(1), Gun2, Damage2, 2);
			break;
		case MoveType.Defend:
			enemyMove = DefendMove(this, GetMove(2), 0, 0, Defend, cast: true, PerformAction.Animation(this, "defend", 0.5f));
			break;
		case MoveType.LockOn:
		{
			BatOrigin batOrigin = this;
			string move = GetMove(3);
			Type typeFromHandle = typeof(LockedOn);
			int? level = Power;
			PerformAction performAction = PerformAction.Animation(this, "shoot3", 0.5f);
			enemyMove = batOrigin.NegativeMove(move, typeFromHandle, level, null, startAutoDecreasing: false, withSpell: false, performAction);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		yield return enemyMove;
	}

	protected override void UpdateMoveCounters()
	{
		if (AllAliveEnemies.OfType<BatOrigin>().All((BatOrigin enemy) => enemy.RootIndex <= RootIndex && EnemyMoveRng.NextFloat(0f, 1f) * (float)(AllAliveEnemies.Count() - 1) > 0.4f))
		{
			Next = MoveType.LockOn;
			return;
		}
		Next = _pool.Without(Last).Sample(EnemyMoveRng);
		Last = Next;
	}
}
