using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class Yaoshi : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		Buff,
		Lightning
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = ((RootIndex % 2 != 0) ? MoveType.Buff : MoveType.Shoot);
		CountDown = EnemyMoveRng.NextInt(1, 2);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<RockHard>(this, Count1);
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			if (!(allAliveEnemy is Yaoshi) && !allAliveEnemy.HasStatusEffect<RockHardAura>())
			{
				yield return new ApplyStatusEffectAction<RockHardAura>(allAliveEnemy, Count2);
			}
		}
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(SpawnIntoBattle());
	}

	private IEnumerable<BattleAction> SpawnIntoBattle()
	{
		yield return new ApplyStatusEffectAction<RockHard>(this, Count1);
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			if (!(allAliveEnemy is Yaoshi) && !allAliveEnemy.HasStatusEffect<RockHardAura>())
			{
				yield return new ApplyStatusEffectAction<RockHardAura>(allAliveEnemy, Count2);
			}
		}
	}

	protected override void OnDie()
	{
		React(DieReactor());
	}

	private IEnumerable<BattleAction> DieReactor()
	{
		if (!AllAliveEnemies.Any() || AllAliveEnemies.OfType<Yaoshi>().Any())
		{
			yield break;
		}
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			if (allAliveEnemy.HasStatusEffect<RockHardAura>())
			{
				yield return new RemoveStatusEffectAction(allAliveEnemy.GetStatusEffect<RockHardAura>());
			}
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Shoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1);
			break;
		case MoveType.Buff:
		{
			Yaoshi yaoshi = this;
			string move = GetMove(1);
			Type typeFromHandle = typeof(Electric);
			int? level = Power;
			PerformAction performAction = PerformAction.Animation(this, "defend", 0.3f);
			yield return yaoshi.PositiveMove(move, typeFromHandle, level, null, withSpell: false, performAction);
			break;
		}
		case MoveType.Lightning:
			yield return AttackMove(GetMove(2), Gun2, Damage2);
			yield return AddCardMove(null, Library.CreateCards<Xuanguang>(2));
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
			Next = MoveType.Lightning;
			CountDown = EnemyMoveRng.NextInt(3, 4);
			return;
		}
		Next = Next switch
		{
			MoveType.Shoot => MoveType.Buff, 
			MoveType.Buff => MoveType.Shoot, 
			MoveType.Lightning => MoveType.Shoot, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
