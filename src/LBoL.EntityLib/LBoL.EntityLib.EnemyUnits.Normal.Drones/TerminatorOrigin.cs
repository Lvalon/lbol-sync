using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Drones;

[UsedImplicitly]
public abstract class TerminatorOrigin : Drone
{
	private enum MoveType
	{
		TripleShoot,
		ShootAccuracy,
		Repair,
		Stun
	}

	private const int RepairInterval = 4;

	private const float ResultChatTime = 2.5f;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		MoveType.TripleShoot,
		MoveType.ShootAccuracy
	};

	private MoveType Last { get; set; }

	private MoveType Next { get; set; }

	protected override void EnterBattle()
	{
		Next = MoveType.ShootAccuracy;
		CountDown = 4;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<DroneBlock>(this, Defend);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<Appliance>(this));
		React(new ApplyStatusEffectAction<DroneBlock>(this, Defend));
	}

	protected override void Stun()
	{
		Next = MoveType.Stun;
		UpdateTurnMoves();
	}

	private IEnumerable<BattleAction> RepairActions()
	{
		CountDown = 4;
		yield return PerformAction.Chat(this, "Chat.Terminator0".LocalizeWithChar(GameRun), 1.3f, 0.2f);
		yield return PerformAction.Animation(this, "defend", 1.5f);
		int num = MaxHp - Hp;
		if (num == 0)
		{
			yield return PerformAction.Chat(this, "Chat.Terminator1".LocalizeWithChar(GameRun), 2.5f, 0.2f);
			yield return new ApplyStatusEffectAction<Firepower>(this, 2, null, null, null, 1f);
		}
		else if (num < Count1 / 2)
		{
			yield return PerformAction.Chat(this, "Chat.Terminator2".LocalizeWithChar(GameRun), 2.5f, 0.2f);
			yield return new HealAction(this, this, Count1 / 2, HealType.Normal, 1f);
			yield return new ApplyStatusEffectAction<Firepower>(this, 1);
		}
		else
		{
			yield return PerformAction.Chat(this, "Chat.Terminator3".LocalizeWithChar(GameRun), 2.5f, 0.2f);
			yield return new HealAction(this, this, Count1, HealType.Normal, 1f);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.TripleShoot => AttackMove(GetMove(1), Gun2, Damage1, 3), 
			MoveType.ShootAccuracy => AttackMove(GetMove(0), Gun1, Damage2, 1, isAccuracy: true), 
			MoveType.Repair => new SimpleEnemyMove(Intention.Repair(), RepairActions()), 
			MoveType.Stun => new SimpleEnemyMove(Intention.Stun(), PerformActions(GetMove(3), PerformAction.Animation(this, "defend", 0.5f))), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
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
			Next = MoveType.Repair;
		}
		else
		{
			Next = _pool.Without(Last).Sample(EnemyMoveRng);
		}
	}
}
