using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Maoyus;

[UsedImplicitly]
public abstract class MaoyuOrigin : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		OtherMove
	}

	protected virtual Type DebuffType => typeof(Fragil);

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		SetFirstTurn();
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private void SetFirstTurn()
	{
		if (AllAliveEnemies.Count((EnemyUnit enemy) => enemy is MaoyuOrigin) >= 3)
		{
			List<MaoyuOrigin> list = new List<MaoyuOrigin>();
			foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
			{
				if (allAliveEnemy is MaoyuOrigin item)
				{
					list.Add(item);
				}
			}
			if (list.First() != this)
			{
				return;
			}
			list.Shuffle(EnemyMoveRng);
			{
				foreach (var item4 in list.WithIndices())
				{
					int item2 = item4.index;
					MaoyuOrigin item3 = item4.elem;
					item3.CountDown = item2 % 3;
					item3.Next = ((item3.CountDown <= 0) ? MoveType.OtherMove : MoveType.Shoot);
				}
				return;
			}
		}
		CountDown = EnemyMoveRng.NextInt(0, 2);
		Next = ((CountDown <= 0) ? MoveType.OtherMove : MoveType.Shoot);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<MaoyuBlock>(this, Defend + EnemyBattleRng.NextInt(0, 2));
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<MaoyuBlock>(this, Defend + EnemyBattleRng.NextInt(0, 2)));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Shoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, 2));
			break;
		case MoveType.OtherMove:
		{
			IEnemyMove enemyMove;
			if (Power <= 0)
			{
				MaoyuOrigin maoyuOrigin = this;
				string move = GetMove(1);
				Type debuffType = DebuffType;
				int? duration = Count1;
				PerformAction performAction = PerformAction.Animation(this, "shoot3", 0.3f);
				enemyMove = maoyuOrigin.NegativeMove(move, debuffType, null, duration, startAutoDecreasing: false, withSpell: false, performAction);
			}
			else
			{
				MaoyuOrigin maoyuOrigin2 = this;
				string move2 = GetMove(1);
				Type typeFromHandle = typeof(Firepower);
				int? level = Power;
				PerformAction performAction = PerformAction.Animation(this, "defend", 0.3f);
				enemyMove = maoyuOrigin2.PositiveMove(move2, typeFromHandle, level, null, withSpell: false, performAction);
			}
			yield return enemyMove;
			CountDown = EnemyMoveRng.NextInt(2, 3);
			if (Power > 0)
			{
				int countDown = CountDown + 1;
				CountDown = countDown;
			}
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
		Next = ((CountDown <= 0) ? MoveType.OtherMove : MoveType.Shoot);
	}
}
