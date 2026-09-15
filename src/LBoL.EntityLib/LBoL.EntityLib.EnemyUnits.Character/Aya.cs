using System;
using System.Collections.Generic;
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
public sealed class Aya : EnemyUnit
{
	private enum MoveType
	{
		ShootAccuracy,
		DoubleShoot,
		AyaNews
	}

	private MoveType Next { get; set; }

	private int AyaNewsHappenCount { get; set; }

	private int AyaNewsCountDown { get; set; }

	private int ShootCountDown { get; set; }

	private Type SpecialReport { get; set; }

	private bool AyaIsDamaged { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.AyaNews;
		AyaNewsHappenCount = 0;
		AyaNewsCountDown = 3;
		ShootCountDown = 2;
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
		ReactBattleEvent(DamageReceived, OnDamageReceived);
		AyaIsDamaged = false;
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Chat(this, "Chat.Aya1".LocalizeWithChar(GameRun), 3.5f, 0.5f);
		yield return new ApplyStatusEffectAction<WindGirl>(this, Count1);
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs arg)
	{
		if (!AyaIsDamaged)
		{
			yield return PerformAction.Chat(this, "Chat.Aya2".LocalizeWithChar(GameRun), 3f);
			AyaIsDamaged = true;
		}
	}

	private IEnumerable<BattleAction> AyaNewsActions()
	{
		int ayaNewsHappenCount = AyaNewsHappenCount + 1;
		AyaNewsHappenCount = ayaNewsHappenCount;
		AyaNewsCountDown = 3;
		if (AyaNewsHappenCount == 3)
		{
			string str = "Chat.Aya3".LocalizeFormatWithChar(GameRun, Battle.Player.GetName());
			yield return PerformAction.Spell(this, "取材完毕");
			yield return PerformAction.Chat(this, str, 3f, 1f);
			yield return new ApplyStatusEffectAction<InterviewDone>(this);
		}
		List<Card> cards = new List<Card>
		{
			Library.CreateCard(typeof(AyaNews)),
			HasStatusEffect<InterviewDone>() ? Library.CreateCard(SpecialReport) : Library.CreateCard(typeof(AyaNews)),
			Library.CreateCard(typeof(AyaNews))
		};
		yield return new EnemyMoveAction(this, GetMove(3));
		yield return PerformAction.Animation(this, "skill1", 1f);
		yield return new AddCardsToDiscardAction(cards);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.ShootAccuracy:
			yield return AttackMove(GetMove(0), Gun2, Damage2 + EnemyBattleRng.NextInt(0, 2), 1, isAccuracy: true, "Instant", withSpell: true);
			break;
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(1), Gun1, Damage1 + EnemyBattleRng.NextInt(0, 1), 2, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.AyaNews:
			yield return new SimpleEnemyMove(Intention.AddCard().WithMoveName(GetMove(2)), AyaNewsActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		int ayaNewsCountDown = AyaNewsCountDown - 1;
		AyaNewsCountDown = ayaNewsCountDown;
		if (AyaNewsCountDown <= 0)
		{
			Next = MoveType.AyaNews;
		}
		else if (HasStatusEffect<InterviewDone>() || AyaIsDamaged)
		{
			ayaNewsCountDown = ShootCountDown - 1;
			ShootCountDown = ayaNewsCountDown;
			if (ShootCountDown <= 0)
			{
				Next = MoveType.ShootAccuracy;
				ShootCountDown = EnemyMoveRng.NextInt(2, 3);
			}
			else
			{
				Next = MoveType.DoubleShoot;
			}
		}
		else
		{
			Next = MoveType.AyaNews;
		}
	}
}
