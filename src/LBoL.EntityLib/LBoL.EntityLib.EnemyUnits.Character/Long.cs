using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Long : EnemyUnit
{
	private enum MoveType
	{
		ShootAddCard,
		ShootGraze,
		Spell,
		Escape
	}

	private MoveType Next { get; set; }

	private Type SpecialReport { get; set; }

	private int LightLevel => GetStatusEffect<LongLight>()?.Level ?? 0;

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.ShootAddCard;
		CountDown = 3;
		switch (GameRun.Player.Id)
		{
		case "Reimu":
			SpecialReport = typeof(AyaNewsReimuSp);
			break;
		case "Marisa":
			SpecialReport = typeof(AyaNewsMarisaSp);
			break;
		case "Sakuya":
			SpecialReport = typeof(AyaNewsSakuyaSp);
			break;
		case "Cirno":
			SpecialReport = typeof(AyaNewsCirnoSp);
			break;
		case "Koishi":
			SpecialReport = typeof(AyaNewsKoishiSp);
			break;
		default:
			SpecialReport = typeof(AyaNewsReimuSp);
			Debug.LogWarning("This character needs a new special report in Aya battle.");
			break;
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(StatusEffectAdded, OnStatusEffectAdded);
		HandleBattleEvent(DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		switch (Difficulty)
		{
		case GameDifficulty.Hard:
			yield return new ApplyStatusEffectAction<LongLight>(this, 1);
			break;
		case GameDifficulty.Lunatic:
			yield return new ApplyStatusEffectAction<LongLight>(this, 2);
			break;
		}
		yield return new AddCardsToHandAction(Library.CreateCards<Bribery>(1));
	}

	private void OnStatusEffectAdded(StatusEffectApplyEventArgs arg)
	{
		if (!(arg.Effect is LongEscape))
		{
			return;
		}
		LongEscape statusEffect = GetStatusEffect<LongEscape>();
		if (Hp <= statusEffect.Level)
		{
			Next = MoveType.Escape;
			if (IsInTurn)
			{
				Debug.LogError("放水不应该在龙的回合内施加给她。");
			}
			else
			{
				UpdateTurnMoves();
			}
		}
	}

	private void OnDamageReceived(DamageEventArgs args)
	{
		if (!HasStatusEffect<LongEscape>())
		{
			return;
		}
		LongEscape statusEffect = GetStatusEffect<LongEscape>();
		if (Hp <= statusEffect.Level)
		{
			Next = MoveType.Escape;
			if (!IsInTurn)
			{
				UpdateTurnMoves();
			}
		}
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		foreach (BattleAction item in AttackActions(null, Gun3, Damage3 + 4 * LightLevel, 1, isAccuracy: true))
		{
			yield return item;
		}
		yield return new ApplyStatusEffectAction<LongLight>(this, 1);
		if (!Battle.EnumerateAllCardsButExile().Any((Card card) => card is Bribery))
		{
			yield return new AddCardsToHandAction(Library.CreateCards<Bribery>(1));
		}
	}

	private IEnumerable<BattleAction> EscapeActions()
	{
		yield return PerformAction.Chat(this, "Chat.LongEscape1".Localize(), 3f, 0f, 3.2f);
		yield return PerformAction.Chat(this, "Chat.LongEscape2".Localize(), 3f, 0f, 3.2f);
		yield return new EscapeAction(this);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.ShootAddCard:
		{
			yield return AttackMove(GetMove(0), Gun1, Damage1 + 2 * LightLevel, 3, isAccuracy: false, multiGun: false, withSpell: true);
			int lightLevel = LightLevel;
			Card[] array = ((lightLevel >= 4) ? new Card[4]
			{
				Library.CreateCard<Xuanguang>(),
				Library.CreateCard<AyaNews>(),
				Library.CreateCard(SpecialReport),
				Library.CreateCard<Xuanguang>()
			} : (lightLevel switch
			{
				0 => new Card[3]
				{
					Library.CreateCard<Xingguang>(),
					Library.CreateCard<AyaNews>(),
					Library.CreateCard<Xingguang>()
				}, 
				1 => new Card[3]
				{
					Library.CreateCard<Xingguang>(),
					Library.CreateCard<AyaNews>(),
					Library.CreateCard<Xuanguang>()
				}, 
				2 => new Card[3]
				{
					Library.CreateCard<Xingguang>(),
					Library.CreateCard(SpecialReport),
					Library.CreateCard<Xuanguang>()
				}, 
				3 => new Card[3]
				{
					Library.CreateCard<Xuanguang>(),
					Library.CreateCard(SpecialReport),
					Library.CreateCard<Xuanguang>()
				}, 
				_ => null, 
			}));
			IEnumerable<Card> cards = array;
			yield return AddCardMove(null, cards);
			break;
		}
		case MoveType.ShootGraze:
			yield return AttackMove(GetMove(1), Gun2, Damage2 + 2 * LightLevel, 2, isAccuracy: false, multiGun: false, withSpell: true);
			yield return DefendMove(this, null, 0, 0, 3, cast: false);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(2, 3), Damage3 + 4 * LightLevel, isAccuracy: true), SpellActions());
			break;
		case MoveType.Escape:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 4)), EscapeActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (Next != MoveType.Escape)
		{
			int lightLevel = CountDown;
			if (lightLevel == 1 || lightLevel == 2)
			{
				yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
			}
		}
	}

	protected override void UpdateMoveCounters()
	{
		if (HasStatusEffect<LongEscape>())
		{
			LongEscape statusEffect = GetStatusEffect<LongEscape>();
			if (Hp <= statusEffect.Level)
			{
				Next = MoveType.Escape;
				return;
			}
		}
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.Spell;
			CountDown = 4;
		}
		else
		{
			Next = ((CountDown == 2) ? MoveType.ShootGraze : MoveType.ShootAddCard);
		}
	}
}
