using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class Fox : EnemyUnit
{
	private enum MoveType
	{
		Attack,
		AttackLarge,
		Debuff
	}

	private int _chatIndicator;

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Debuff;
		CountDown = 2;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		_chatIndicator = UnityEngine.Random.Range(1, 3);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Chat(this, "Chat.Fox0".LocalizeWithChar(GameRun), 3f);
	}

	private IEnumerable<BattleAction> CharmActions()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "defend", 0.3f);
		PlayerUnit player = Battle.Player;
		int? limit = 3;
		yield return new ApplyStatusEffectAction<FoxCharm>(player, null, null, null, limit);
		yield return PerformAction.Chat(this, ("Chat.Fox" + _chatIndicator).LocalizeWithChar(GameRun), 3f, 0f, 2f);
		_chatIndicator = 3 - _chatIndicator;
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		foreach (BattleAction item in AttackActions(GetMove(1), Gun2, Damage2, 1, isAccuracy: true))
		{
			yield return item;
		}
		PlayerUnit player = Battle.Player;
		int? duration = Power;
		yield return new ApplyStatusEffectAction<Weak>(player, null, duration, null, null, 0f, startAutoDecreasing: false);
		yield return new ApplyStatusEffectAction<Firepower>(this, Power);
		yield return PerformAction.Chat(this, ("Chat.Fox" + _chatIndicator).LocalizeWithChar(GameRun), 3f, 0f, 1f);
		_chatIndicator = 3 - _chatIndicator;
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Attack:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 2, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.AttackLarge:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetMove(1), Damage2, isAccuracy: true), SpellActions());
			break;
		case MoveType.Debuff:
			yield return new SimpleEnemyMove(Intention.NegativeEffect("Charm").WithMoveName(GetMove(2)), CharmActions());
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
			Next = (Battle.Player.HasStatusEffect<FoxCharm>() ? MoveType.AttackLarge : MoveType.Debuff);
			CountDown = ((EnemyMoveRng.NextFloat(0f, 1f) < 0.8f) ? 3 : 2);
		}
		else
		{
			Next = MoveType.Attack;
		}
	}
}
