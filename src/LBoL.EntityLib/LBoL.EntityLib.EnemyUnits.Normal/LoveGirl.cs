using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.Cards.Other.Misfortune;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class LoveGirl : EnemyUnit
{
	private enum MoveType
	{
		Attack,
		Spell
	}

	private MoveType Next { get; set; }

	private string SpellCardName => GetSpellCardName(null, 1);

	protected override void OnEnterBattle(BattleController battle)
	{
		CountDown = 7;
		UpdateMoveCounters();
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<LoveLetter>(Count1), DrawZoneTarget.Random);
		yield return new ApplyStatusEffectAction<LoveGirlDamageReduce>(this, Count1);
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		yield return PerformAction.Chat(this, "Chat.LoveGirlEscape".Localize(), 3f, 0f, 3f);
		yield return new AddCardsToDeckAction(Library.CreateCards<Regret>(1));
		yield return new EscapeAction(this);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Attack:
			yield return AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, Damage2), 2);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCardName), SpellActions());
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
		int countDown = CountDown - 1;
		CountDown = countDown;
		Next = ((CountDown <= 0) ? MoveType.Spell : MoveType.Attack);
	}
}
