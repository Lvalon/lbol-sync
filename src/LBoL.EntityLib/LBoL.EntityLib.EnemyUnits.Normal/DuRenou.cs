using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class DuRenou : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		PoisonShoot,
		Buff
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = ((RootIndex % 2 != 0) ? MoveType.PoisonShoot : MoveType.Shoot);
		CountDown = EnemyMoveRng.NextInt(1, 3);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<DeathPoison>(this, Count1);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<DeathPoison>(this, Count1));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Shoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 2);
			break;
		case MoveType.PoisonShoot:
			yield return AttackMove(GetMove(1), Gun2, Damage2 + EnemyBattleRng.NextInt(0, 2), 1, isAccuracy: true);
			yield return NegativeMove(null, typeof(Poison), Power);
			break;
		case MoveType.Buff:
		{
			DuRenou duRenou = this;
			string move = GetMove(2);
			Type typeFromHandle = typeof(DeathPoison);
			int? level = Count1;
			PerformAction performAction = PerformAction.Animation(this, "defend", 0.3f);
			yield return duRenou.PositiveMove(move, typeFromHandle, level, null, withSpell: false, performAction);
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.Buff;
			CountDown = EnemyMoveRng.NextInt(3, 4);
			return;
		}
		Next = Next switch
		{
			MoveType.Shoot => MoveType.PoisonShoot, 
			MoveType.PoisonShoot => MoveType.Shoot, 
			MoveType.Buff => MoveType.Shoot, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
