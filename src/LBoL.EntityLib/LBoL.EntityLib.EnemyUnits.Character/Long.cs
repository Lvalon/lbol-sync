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
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Long : EnemyUnit
{
	private enum MoveType
	{
		ShootGraze,
		ShootAddCard,
		BuffAddCard,
		Spell,
		Escape
	}

	private bool _paperChatOnce;

	private int _paperCountDown;

	private MoveType LastAttack { get; set; }

	private MoveType Next { get; set; }

	private Type SpecialReport { get; set; }

	private int LightLevel => GetStatusEffect<LongLight>()?.Level ?? 0;

	protected override void OnEnterBattle(BattleController battle)
	{
		MoveType lastAttack = (Next = MoveType.ShootAddCard);
		LastAttack = lastAttack;
		_paperCountDown = 2;
		CountDown = 3;
		switch (battle.Player.Id)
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
		case "Alice":
			SpecialReport = typeof(AyaNewsAliceSp);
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
		if (GameRun.Difficulty == GameDifficulty.Lunatic)
		{
			yield return new ApplyStatusEffectAction<LongLight>(this, 1);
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
				Debug.LogError("LongEscape should not add to Long during her turn.");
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
		foreach (BattleAction item in AttackActions(null, Gun3, Damage3, 1, isAccuracy: true))
		{
			yield return item;
		}
		yield return new ApplyStatusEffectAction<LongLight>(this, 1);
		if (!Battle.EnumerateAllCardsButExile().Any((Card card) => card is Bribery))
		{
			yield return new AddCardsToHandAction(Library.CreateCard<Bribery>());
		}
	}

	private IEnumerable<BattleAction> AddPapersAction()
	{
		if (!_paperChatOnce)
		{
			PlayerUnit player = Battle.Player;
			string text = (player.HasHomeName ? player.GetHomeName() : "Chat.LongPlace".LocalizeWithChar(GameRun));
			yield return PerformAction.Chat(this, "Chat.LongPaper".LocalizeFormatWithChar(GameRun, text), 3f, 0f, 1.5f);
		}
		yield return PerformAction.Animation(this, "defend", 0.5f);
		int lightLevel = LightLevel;
		List<Card> list = ((lightLevel >= 3) ? new List<Card>
		{
			Library.CreateCard<AyaNews>(),
			Library.CreateCard(SpecialReport),
			Library.CreateCard<AyaNews>()
		} : (lightLevel switch
		{
			0 => new List<Card>
			{
				Library.CreateCard<HatateNews>(),
				Library.CreateCard<AyaNews>(),
				Library.CreateCard<HatateNews>()
			}, 
			1 => new List<Card>
			{
				Library.CreateCard<AyaNews>(),
				Library.CreateCard<HatateNews>(),
				Library.CreateCard<AyaNews>()
			}, 
			2 => new List<Card>
			{
				Library.CreateCard<HatateNews>(),
				Library.CreateCard(SpecialReport),
				Library.CreateCard<AyaNews>()
			}, 
			_ => null, 
		}));
		List<Card> cards = list;
		yield return new AddCardsToDiscardAction(cards);
		if (!_paperChatOnce)
		{
			_paperChatOnce = true;
			yield return PerformAction.Chat(Battle.Player, "Chat.LongPaperPlayer".LocalizeWithChar(GameRun), 3f, 0f, 1.5f);
		}
	}

	private IEnumerable<BattleAction> EscapeActions()
	{
		yield return PerformAction.Chat(this, "Chat.LongEscape1".LocalizeWithChar(GameRun), 3f, 0f, 3.2f);
		yield return PerformAction.Chat(this, "Chat.LongEscape2".LocalizeWithChar(GameRun), 3f, 0f, 3.2f);
		yield return new EscapeAction(this);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.ShootAddCard:
		{
			yield return AttackMove(GetMove(0), Gun1, Damage1, 3, isAccuracy: false, "Instant", withSpell: true);
			int lightLevel = LightLevel;
			Card[] array = ((lightLevel >= 3) ? new Card[3]
			{
				Library.CreateCard<Yueguang>(),
				Library.CreateCard<Xuanguang>(),
				Library.CreateCard<Riguang>()
			} : (lightLevel switch
			{
				0 => new Card[2]
				{
					Library.CreateCard<Xingguang>(),
					Library.CreateCard<Xingguang>()
				}, 
				1 => new Card[2]
				{
					Library.CreateCard<Xingguang>(),
					Library.CreateCard<Xuanguang>()
				}, 
				2 => new Card[2]
				{
					Library.CreateCard<Riguang>(),
					Library.CreateCard<Xuanguang>()
				}, 
				_ => null, 
			}));
			IEnumerable<Card> cards = array;
			yield return AddCardMove(null, cards);
			break;
		}
		case MoveType.ShootGraze:
			yield return AttackMove(GetMove(1), Gun2, Damage2, 2, isAccuracy: false, "Instant", withSpell: true);
			yield return DefendMove(this, null, 0, 0, 3, cast: false);
			break;
		case MoveType.BuffAddCard:
			yield return new SimpleEnemyMove(Intention.AddCard().WithMoveName(GetMove(5)), AddPapersAction());
			yield return PositiveMove(null, typeof(Firepower), Power);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(2, 3), Damage3, isAccuracy: true), SpellActions());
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
			CountDown = EnemyMoveRng.NextInt(4, 5);
			return;
		}
		_paperCountDown--;
		if (_paperCountDown <= 0)
		{
			Next = MoveType.BuffAddCard;
			_paperCountDown = EnemyMoveRng.NextInt(3, 4);
		}
		else if (LastAttack == MoveType.ShootAddCard)
		{
			MoveType lastAttack = (Next = MoveType.ShootGraze);
			LastAttack = lastAttack;
		}
		else
		{
			MoveType lastAttack = (Next = MoveType.ShootAddCard);
			LastAttack = lastAttack;
		}
	}
}
