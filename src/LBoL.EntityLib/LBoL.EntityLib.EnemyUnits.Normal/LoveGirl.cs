using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.Cards.Misfortune;
using LBoL.EntityLib.Exhibits.Adventure;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class LoveGirl : EnemyUnit
{
	private enum MoveType
	{
		Attack,
		Escape,
		FallInLove
	}

	private bool _nextLove;

	private MoveType Next { get; set; }

	private string EscapeMoveName => GetSpellCardName(null, 1);

	private string FallInLoveMoveName => GetSpellCardName(null, 2);

	protected override void OnEnterBattle(BattleController battle)
	{
		CountDown = 7;
		UpdateMoveCounters();
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(StatusEffectAdded, OnStatusEffectAdded);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Effect(this, "LoveGirlEffectManager", 0f, null, 0f, PerformAction.EffectBehavior.Add);
		yield return new ApplyStatusEffectAction<LoveGirlDamageReduce>(this, Count1);
		yield return PerformAction.Animation(this, "shoot3", 1.5f);
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<LoveLetter>(Count1), DrawZoneTarget.Random, AddCardsType.OneByOne);
	}

	private void OnStatusEffectAdded(StatusEffectApplyEventArgs args)
	{
		if (args.Effect is LoveGirlDamageIncrease && HasStatusEffect<LoveGirlDamageIncrease>())
		{
			if (IsInTurn)
			{
				_nextLove = true;
				return;
			}
			Next = MoveType.FallInLove;
			UpdateTurnMoves();
		}
	}

	private IEnumerable<BattleAction> EscapeActions()
	{
		yield return PerformAction.Chat(this, "Chat.LoveGirlEscape".LocalizeWithChar(GameRun), 3f, 0f, 3f);
		yield return new AddCardsToDeckAction(Library.CreateCards<Regret>(1));
		yield return new EscapeAction(this);
	}

	private IEnumerable<BattleAction> FallInLoveActions()
	{
		yield return PerformAction.Chat(this, "Chat.LoveGirlFallInLove".LocalizeWithChar(GameRun), 3f, 0f, 3f);
		if (!GameRun.Player.HasExhibit<Qingshu>())
		{
			GameRun.ExtraExhibitReward = Library.CreateExhibit<Qingshu>();
		}
		yield return new EscapeAction(this);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Attack:
			yield return AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, Damage2), 2);
			break;
		case MoveType.Escape:
			yield return new SimpleEnemyMove(Intention.SpellCard(EscapeMoveName), EscapeActions());
			break;
		case MoveType.FallInLove:
			yield return new SimpleEnemyMove(Intention.SpellCard(FallInLoveMoveName), FallInLoveActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (CountDown > 0)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
		}
	}

	protected override void UpdateMoveCounters()
	{
		if (_nextLove)
		{
			Next = MoveType.FallInLove;
			return;
		}
		int countDown = CountDown - 1;
		CountDown = countDown;
		Next = ((CountDown <= 0) ? MoveType.Escape : MoveType.Attack);
	}
}
