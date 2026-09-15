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
using LBoL.EntityLib.EnemyUnits.Normal.Drones;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class HetongKailang : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		Repair,
		Buff
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Buff;
		CountDown = 5;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		HetongKailang target = this;
		int? duration = Count2;
		yield return new ApplyStatusEffectAction<GuangxueMicai>(target, null, duration);
	}

	private IEnumerable<BattleAction> RepairActions()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		List<EnemyUnit> list = AllAliveEnemies.Where((EnemyUnit enemy) => enemy is Drone && enemy.MaxHp - enemy.Hp >= Count1 / 2).ToList();
		if (list.Count >= 1)
		{
			EnemyUnit target = list.Sample(EnemyMoveRng);
			yield return PerformAction.Animation(this, "shoot3", 0.8f, "MetalHit3", 0.6f);
			yield return new HealAction(this, target, Count1);
			if (target.Hp >= target.MaxHp - Count1 / 2)
			{
				yield return PerformAction.Chat(this, "Chat.HetongKailang1".LocalizeWithChar(GameRun), 3f, 0.5f);
			}
			else
			{
				yield return PerformAction.Chat(this, "Chat.HetongKailang2".LocalizeWithChar(GameRun), 3f, 0.5f);
			}
		}
		else
		{
			yield return new CastBlockShieldAction(this, this, Defend, 0);
		}
	}

	private IEnumerable<BattleAction> BuffActions()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Chat(this, "Chat.HetongKailang3".LocalizeWithChar(GameRun), 3f);
		yield return PerformAction.Animation(this, "defend", 0.3f);
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			yield return new ApplyStatusEffectAction<Firepower>(allAliveEnemy, Power, null, null, null, 0.2f);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Shoot => AttackMove(GetMove(0), Gun1, Damage1), 
			MoveType.Repair => new SimpleEnemyMove(Intention.Repair(), RepairActions()), 
			MoveType.Buff => new SimpleEnemyMove(Intention.PositiveEffect(), BuffActions()), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0 && AllAliveEnemies.Count() >= 2)
		{
			Next = MoveType.Buff;
		}
		else if (AllAliveEnemies.Where((EnemyUnit enemy) => enemy is Drone && enemy.MaxHp - enemy.Hp >= Count1 / 2).ToList().Count >= 1)
		{
			Next = MoveType.Repair;
		}
		else
		{
			Next = MoveType.Shoot;
		}
	}
}
