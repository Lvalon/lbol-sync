using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Opponent;

[UsedImplicitly]
public sealed class Sakuya : EnemyUnit
{
	private enum MoveType
	{
		MultiShoot,
		ShootDebuff,
		Defend,
		AddCards,
		Spell
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.MultiShoot,
			2f
		},
		{
			MoveType.ShootDebuff,
			2f
		},
		MoveType.Defend
	};

	private MoveType Next { get; set; }

	private MoveType Last { get; set; }

	private string SpellCardName => GetSpellCardName(4, 5);

	private int AddCardsCountDown { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.MultiShoot;
		Last = Next;
		CountDown = 5;
		AddCardsCountDown = 1;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		Sakuya target = this;
		int? level = ((GameRun.Difficulty == GameDifficulty.Lunatic) ? 10 : 5);
		int? limit = 8;
		yield return new ApplyStatusEffectAction<PrivateSquare>(target, level, null, null, limit);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		int? level = ((GameRun.Difficulty == GameDifficulty.Lunatic) ? 10 : 5);
		int? limit = 8;
		React(new ApplyStatusEffectAction<PrivateSquare>(this, level, null, null, limit));
		React(new ApplyStatusEffectAction<MirrorImage>(this));
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		yield return new DamageAction(this, Battle.Player, DamageInfo.Attack(Damage4, isAccuracy: true), Gun4);
		Sakuya target = this;
		int? level = 5;
		int? limit = 8;
		yield return new ApplyStatusEffectAction<PrivateSquare>(target, level, null, null, limit);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 4, isAccuracy: false, multiGun: false, withSpell: true);
			break;
		case MoveType.ShootDebuff:
		{
			yield return AttackMove(GetMove(1), Gun2, Damage2, 2, isAccuracy: false, multiGun: false, withSpell: true);
			Sakuya sakuya = this;
			Type typeFromHandle = typeof(Fragil);
			int? duration = 1;
			yield return sakuya.NegativeMove(null, typeFromHandle, null, duration, startAutoDecreasing: false);
			break;
		}
		case MoveType.Defend:
			yield return DefendMove(this, GetMove(2), 0, Defend, Count1);
			break;
		case MoveType.AddCards:
			yield return AddCardMove(GetMove(3), typeof(SakuyaLock), 2, AddCardZone.Draw, PerformAction.Animation(this, "shoot3", 0.3f), withSpell: true);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCardName, Damage4, isAccuracy: true), SpellActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		int countDown = CountDown;
		if (countDown == 1 || countDown == 2)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.Spell;
			CountDown = EnemyMoveRng.NextInt(5, 6);
			return;
		}
		countDown = AddCardsCountDown - 1;
		AddCardsCountDown = countDown;
		if (AddCardsCountDown <= 0)
		{
			Next = MoveType.AddCards;
			AddCardsCountDown = EnemyMoveRng.NextInt(3, 4);
		}
		else
		{
			Next = _pool.Without(Last).Sample(EnemyMoveRng);
			Last = Next;
		}
	}
}
