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
			Debug.LogWarning("This player needs a new special report in Aya battle.");
			break;
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(StatusEffectAdded, OnStatusEffectAdded);
		HandleBattleEvent(DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			yield return new ApplyStatusEffectAction<LongLight>(this, 1);
		}
		yield return new AddCardsToDrawZoneAction(Library.CreateCards<Bribery>(1), DrawZoneTarget.Random);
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

	private IEnumerable<BattleAction> SpellActions(int currentLevel)
	{
		foreach (BattleAction item in AttackActions(null, Gun3, Damage3 + Damage4 * Math.Max(0, currentLevel - 4), 1, isAccuracy: true))
		{
			yield return item;
		}
		yield return new ApplyStatusEffectAction<LongLight>(this, 1);
		if (!Battle.EnumerateAllCardsButExile().Any((Card card) => card is Bribery))
		{
			yield return new AddCardsToDrawZoneAction(Library.CreateCards<Bribery>(1), DrawZoneTarget.Random);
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
		int currentLevel = 0;
		if (HasStatusEffect<LongLight>())
		{
			currentLevel = GetStatusEffect<LongLight>().Level;
		}
		switch (Next)
		{
		case MoveType.ShootAddCard:
		{
			yield return AttackMove(GetMove(0), Gun1, Damage1, 3, isAccuracy: false, multiGun: false, withSpell: true);
			IEnumerable<Card> cards = null;
			if (currentLevel < 4)
			{
				switch (currentLevel)
				{
				case 0:
					cards = new Card[2]
					{
						Library.CreateCard<Xingguang>(),
						Library.CreateCard<AyaNews>()
					};
					break;
				case 1:
					cards = new Card[2]
					{
						Library.CreateCard<Xuanguang>(),
						Library.CreateCard<AyaNews>()
					};
					break;
				case 2:
					cards = new Card[3]
					{
						Library.CreateCard<Xuanguang>(),
						Library.CreateCard<AyaNews>(),
						Library.CreateCard<Xingguang>()
					};
					break;
				case 3:
					cards = new Card[3]
					{
						Library.CreateCard<Xuanguang>(),
						Library.CreateCard<AyaNews>(),
						Library.CreateCard<Xuanguang>()
					};
					break;
				}
			}
			else
			{
				cards = new Card[3]
				{
					Library.CreateCard<Xuanguang>(),
					Library.CreateCard(SpecialReport),
					Library.CreateCard<Xuanguang>()
				};
			}
			yield return AddCardMove(null, cards);
			break;
		}
		case MoveType.ShootGraze:
			yield return AttackMove(GetMove(1), Gun2, Damage2, 1, isAccuracy: false, multiGun: false, withSpell: true);
			yield return DefendMove(this, null, 0, 0, Defend, cast: false);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(2, 3), Damage3 + Damage4 * Math.Max(0, currentLevel - 4), isAccuracy: true), SpellActions(currentLevel));
			break;
		case MoveType.Escape:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 4)), EscapeActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (Next != MoveType.Escape)
		{
			int countDown = CountDown;
			if (countDown == 1 || countDown == 2)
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
