using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;

namespace LBoL.EntityLib.EnemyUnits.Opponent;

[UsedImplicitly]
public sealed class Koishi : EnemyUnit
{
	private enum MoveType
	{
		DoubleShoot,
		Shoot,
		Defend
	}

	private const int DefendTurnAmount = 3;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		MoveType.Shoot,
		MoveType.DoubleShoot
	};

	private MoveType Next { get; set; }

	private int DefendCountDown { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		DefendCountDown = 2;
		ReactBattleEvent(battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Chat(this, "Chat.NotReady".Localize(), 4f, 1f);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(0), "EKoishiShoot2", Damage1, 2);
			break;
		case MoveType.Shoot:
			yield return AttackMove(GetMove(1), "EKoishiShoot1", Damage2);
			break;
		case MoveType.Defend:
			yield return DefendMove(this, GetMove(2), Defend);
			yield return PositiveMove(null, typeof(Firepower), Power);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		int defendCountDown = DefendCountDown - 1;
		DefendCountDown = defendCountDown;
		if (DefendCountDown < 1)
		{
			Next = MoveType.Defend;
			DefendCountDown = 3;
			return;
		}
		switch (Next)
		{
		case MoveType.DoubleShoot:
			Next = MoveType.Shoot;
			break;
		case MoveType.Shoot:
			Next = MoveType.DoubleShoot;
			break;
		case MoveType.Defend:
			Next = _pool.Sample(EnemyMoveRng);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
