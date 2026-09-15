using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class SickGirl : EnemyUnit
{
	private enum MoveType
	{
		Attack,
		Buff
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		CountDown = EnemyMoveRng.NextInt(1, 3);
		UpdateMoveCounters();
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Chat(this, "Chat.SickGirl".LocalizeWithChar(GameRun), 2f);
		yield return new ApplyStatusEffectAction<DeathVulnerable>(this, Count1);
	}

	private IEnumerable<BattleAction> BuffActions()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		yield return new ApplyStatusEffectAction<Firepower>(this, Power);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Attack:
			yield return AttackMove(GetMove(0), Gun1, Damage1);
			break;
		case MoveType.Buff:
			yield return new SimpleEnemyMove(Intention.PositiveEffect(), BuffActions());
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
			Next = MoveType.Buff;
			CountDown = ((EnemyMoveRng.NextFloat(0f, 1f) < 0.8f) ? 3 : 2);
		}
		else
		{
			Next = MoveType.Attack;
		}
	}
}
