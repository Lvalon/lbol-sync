using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Opponent;

[UsedImplicitly]
public sealed class Marisa : EnemyUnit
{
	private enum MoveType
	{
		MultiShoot,
		ShootAddCard,
		ShootGraze,
		AddCards,
		Charge,
		Spell
	}

	private int _spellTimes;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		MoveType.MultiShoot,
		MoveType.ShootAddCard,
		MoveType.ShootGraze
	};

	private MoveType Next { get; set; }

	private MoveType Last { get; set; }

	private string SpellCardName => GetSpellCardName(5, 6);

	private int AddCardsCountDown { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.ShootAddCard;
		CountDown = 5;
		AddCardsCountDown = 3;
		_spellTimes = 0;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<FirepowerIsJustice>(this);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<FirepowerIsJustice>(this));
		React(new ApplyStatusEffectAction<MirrorImage>(this));
	}

	private IEnumerable<BattleAction> ChargeActions()
	{
		yield return new EnemyMoveAction(this, GetMove(4));
		yield return PerformAction.Animation(this, "defend", 0.5f);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1 + _spellTimes, 3, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.ShootAddCard:
			yield return AttackMove(GetMove(1), Gun2, Damage2 + _spellTimes, 1, isAccuracy: false, "Instant", withSpell: true);
			yield return AddCardMove(null, typeof(Riguang));
			break;
		case MoveType.ShootGraze:
			yield return AttackMove(GetMove(2), Gun3, Damage3 + _spellTimes, 1, isAccuracy: false, "Instant", withSpell: true);
			yield return DefendMove(this, null, 0, 0, Defend);
			break;
		case MoveType.AddCards:
		{
			List<Card> list = new List<Card>
			{
				Library.CreateCard<Xingguang>(),
				Library.CreateCard<Xingguang>(),
				Library.CreateCard<Xingguang>(),
				Library.CreateCard<AyaNews>()
			};
			switch (GameRun.Difficulty)
			{
			case GameDifficulty.Hard:
				list.Add(Library.CreateCard<HatateNews>());
				break;
			case GameDifficulty.Lunatic:
				list.Add(Library.CreateCard<BlackResidue>());
				break;
			}
			list.Shuffle(EnemyMoveRng);
			yield return AddCardMove(GetMove(3), list, AddCardZone.Discard, PerformAction.Animation(this, "defend"), withSpell: true);
			break;
		}
		case MoveType.Charge:
			yield return new SimpleEnemyMove(Intention.Charge(), ChargeActions());
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCardName, Damage4 + _spellTimes * Count1, isAccuracy: true), AttackActions(SpellCardName, Gun4, Damage4 + _spellTimes * Count1, 1, isAccuracy: true));
			_spellTimes++;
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
		if (CountDown == 1 && Difficulty != GameDifficulty.Lunatic)
		{
			Next = MoveType.Charge;
			return;
		}
		countDown = AddCardsCountDown - 1;
		AddCardsCountDown = countDown;
		if (AddCardsCountDown <= 0)
		{
			Next = MoveType.AddCards;
			AddCardsCountDown = EnemyMoveRng.NextInt(4, 5);
		}
		else
		{
			Next = _pool.Without(Last).Sample(EnemyMoveRng);
			Last = Next;
		}
	}
}
