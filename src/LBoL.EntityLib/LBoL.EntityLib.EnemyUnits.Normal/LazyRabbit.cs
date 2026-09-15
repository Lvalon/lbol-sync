using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class LazyRabbit : EnemyUnit
{
	private enum MoveType
	{
		DoNothing,
		Attack,
		Buff
	}

	private EnemyUnit _hardworkRabbit;

	private MoveType Next { get; set; }

	private bool HardworkRabbitAlive => _hardworkRabbit?.IsAlive ?? false;

	private int BaseDamage { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		_hardworkRabbit = AllAliveEnemies.FirstOrDefault((EnemyUnit enemy) => enemy is HardworkRabbit);
		Next = ((!HardworkRabbitAlive) ? MoveType.Attack : MoveType.DoNothing);
		BaseDamage = Damage1;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<InvincibleEternal>(this);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs arg)
	{
		if (IsAlive && arg.Unit is HardworkRabbit)
		{
			if (!IsInTurn)
			{
				UpdateMoveCounters();
				UpdateTurnMoves();
			}
			yield return PerformAction.Chat(this, "Chat.LazyRabbit".LocalizeWithChar(GameRun), 3f, 0f, 1f, talk: false);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.DoNothing:
			yield return new SimpleEnemyMove(Intention.DoNothing().WithMoveName(GetMove(0)), DoNothingActions());
			break;
		case MoveType.Attack:
			yield return new SimpleEnemyMove(Intention.Attack(BaseDamage, 2).WithMoveName(GetMove(1)), MoonRabbitMove());
			yield return new SimpleEnemyMove(Intention.Attack(BaseDamage * 2, isAccuracy: true), MoonRabbitAttack());
			break;
		case MoveType.Buff:
			yield return new SimpleEnemyMove(Intention.PositiveEffect().WithMoveName(GetMove(2)), BuffActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private IEnumerable<BattleAction> MoonRabbitMove()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
	}

	private IEnumerable<BattleAction> MoonRabbitAttack()
	{
		List<DamageAction> damageActions = new List<DamageAction>();
		DamageAction damageAction = new DamageAction(this, Battle.Player, DamageInfo.Attack(BaseDamage), Gun1, GunType.First);
		damageActions.Add(damageAction);
		yield return damageAction;
		if (!Battle.BattleShouldEnd && !IsNotAlive)
		{
			DamageAction damageAction2 = new DamageAction(this, Battle.Player, DamageInfo.Attack(BaseDamage), "Instant", GunType.Middle);
			damageActions.Add(damageAction2);
			yield return damageAction2;
			if (!Battle.BattleShouldEnd && !IsNotAlive)
			{
				DamageAction damageAction3 = new DamageAction(this, Battle.Player, DamageInfo.Attack(BaseDamage * 2, isAccuracy: true), "Instant", GunType.Last);
				damageActions.Add(damageAction3);
				yield return damageAction3;
				yield return new StatisticalTotalDamageAction(damageActions);
				BaseDamage++;
			}
		}
	}

	private IEnumerable<BattleAction> DoNothingActions()
	{
		yield return new EnemyMoveAction(this, GetMove(0));
		yield return PerformAction.Animation(this, "shoot2", 1f);
	}

	private IEnumerable<BattleAction> BuffActions()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "shoot3");
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			EnemyTuanzi statusEffect = allAliveEnemy.GetStatusEffect<EnemyTuanzi>();
			if (statusEffect != null && statusEffect.Level >= Count1)
			{
				yield return new ApplyStatusEffectAction<Firepower>(allAliveEnemy, Power);
			}
			else
			{
				yield return new ApplyStatusEffectAction<EnemyTuanzi>(allAliveEnemy, 1);
			}
		}
	}

	protected override void UpdateMoveCounters()
	{
		Next = (TurnCounter % 3) switch
		{
			0 => (!HardworkRabbitAlive) ? MoveType.Attack : MoveType.DoNothing, 
			1 => MoveType.Attack, 
			2 => MoveType.Buff, 
			_ => Next, 
		};
	}
}
