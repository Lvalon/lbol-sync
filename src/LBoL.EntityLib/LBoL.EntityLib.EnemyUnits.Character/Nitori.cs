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
using LBoL.EntityLib.EnemyUnits.Normal.Drones;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Nitori : EnemyUnit
{
	private enum MoveType
	{
		Summon,
		Shoot,
		Defend
	}

	private readonly RepeatableRandomPool<Type> _droneTypes = new RepeatableRandomPool<Type>
	{
		typeof(ScoutElite),
		typeof(PurifierElite),
		typeof(TerminatorElite)
	};

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Summon;
		CountDown = 3;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		Nitori target = this;
		int? duration = 2;
		yield return new ApplyStatusEffectAction<GuangxueMicai>(target, null, duration);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs arg)
	{
		if (IsAlive && arg.Unit is Drone)
		{
			yield return PerformAction.Chat(this, "Chat.Nitori2".LocalizeWithChar(GameRun), 3f);
		}
	}

	private IEnumerable<BattleAction> SummonActions()
	{
		yield return PerformAction.Spell(this, "改造无人机");
		yield return new EnemyMoveAction(this, GetMove(0));
		yield return PerformAction.Sfx("DroneSummon");
		yield return PerformAction.Animation(this, "shoot2", 0.3f);
		yield return new SpawnEnemyAction(this, _droneTypes.Sample(EnemyBattleRng), 0, 0f, 0.3f, isServant: false);
		yield return PerformAction.Chat(this, "Chat.Nitori1".LocalizeWithChar(GameRun), 3f);
	}

	private IEnumerable<BattleAction> GuangxueMicaiToAll()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "defend", 0.3f);
		if (AllAliveEnemies.Count() >= 2)
		{
			foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
			{
				int? duration = 1;
				yield return new ApplyStatusEffectAction<GuangxueMicai>(allAliveEnemy, null, duration);
			}
		}
		else
		{
			Nitori target = this;
			int? duration = 2;
			yield return new ApplyStatusEffectAction<GuangxueMicai>(target, null, duration);
		}
	}

	private IEnumerable<BattleAction> RepairActions()
	{
		if (AllAliveEnemies.Count() == 1)
		{
			yield return new ApplyStatusEffectAction<Firepower>(this, Power);
		}
		EnemyUnit drone = AllAliveEnemies.FirstOrDefault((EnemyUnit unit) => unit is Drone);
		if (drone != null)
		{
			yield return PerformAction.Animation(this, "shoot3", 0.5f, "MetalHit3", 0.2f);
			yield return new HealAction(this, drone, Count1);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Summon:
			yield return new SimpleEnemyMove(Intention.SpawnDrone().WithMoveName(GetMove(0)), SummonActions());
			Next = MoveType.Shoot;
			break;
		case MoveType.Shoot:
			yield return AttackMove(GetMove(1), Gun1, Damage1, 2, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.Defend:
			yield return new SimpleEnemyMove(Intention.Defend().WithMoveName(GetMove(2)), GuangxueMicaiToAll());
			if (AllAliveEnemies.Count() >= 2)
			{
				yield return new SimpleEnemyMove(Intention.Repair(), RepairActions());
			}
			else
			{
				yield return new SimpleEnemyMove(Intention.PositiveEffect(), RepairActions());
			}
			break;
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
			Next = MoveType.Defend;
			CountDown = EnemyMoveRng.NextInt(3, 4);
		}
		else
		{
			Next = MoveType.Shoot;
		}
	}
}
