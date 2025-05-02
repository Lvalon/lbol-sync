using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Opponent;

[UsedImplicitly]
public sealed class Koishi : EnemyUnit
{
	private enum MoveType
	{
		TripleShoot,
		DoubleShoot,
		ShootDefend,
		Spell
	}

	private enum InspirationType
	{
		White,
		Blue,
		Black,
		Red,
		Green
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		MoveType.TripleShoot,
		MoveType.DoubleShoot,
		MoveType.ShootDefend
	};

	private readonly RepeatableRandomPool<InspirationType> _insPool = new RepeatableRandomPool<InspirationType>
	{
		InspirationType.White,
		InspirationType.Blue,
		InspirationType.Black,
		{
			InspirationType.Red,
			1.5f
		},
		InspirationType.Green
	};

	private MoveType Next { get; set; }

	private MoveType Last { get; set; }

	private InspirationType PreviousInspiration { get; set; }

	private InspirationType NextInspiration { get; set; }

	private RandomGen InspirationRng { get; set; }

	private string SpellCardName => GetSpellCardName(9, 10);

	private int SpellLevel { get; set; }

	private bool HiddenIntention => SpellLevel > 0;

	private int ShieldCount => Defend / 2 + SpellLevel * 2;

	private int AddCardsCount
	{
		get
		{
			if (SpellLevel <= 1)
			{
				return 1;
			}
			return 2;
		}
	}

	private int DebuffDuration
	{
		get
		{
			if (SpellLevel <= 2)
			{
				return 1;
			}
			return 2;
		}
	}

	private int PowerCount
	{
		get
		{
			if (SpellLevel <= 3)
			{
				return 1;
			}
			return 2;
		}
	}

	private int GrazeCount
	{
		get
		{
			if (SpellLevel <= 2)
			{
				return 1;
			}
			return 2;
		}
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		CountDown = 3;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		InspirationRng = EnemyMoveRng;
		NextInspiration = _insPool.Sample(InspirationRng);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			yield return new ApplyStatusEffectAction<KoishiUnknown>(this, 1);
			SpellLevel = 1;
		}
		else
		{
			SpellLevel = 0;
		}
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			React(new ApplyStatusEffectAction<KoishiUnknown>(this, 1));
			SpellLevel = 1;
		}
		else
		{
			SpellLevel = 0;
		}
		React(new ApplyStatusEffectAction<MirrorImage>(this));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.TripleShoot:
			yield return AttackMove(GetMove(6), Gun1, Damage1, 3, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(7), Gun2, Damage2, 2, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.ShootDefend:
			yield return AttackMove(GetMove(8), Gun3, Damage1, 1, isAccuracy: false, "Instant", withSpell: true);
			yield return DefendMove(this, null, Defend);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCardName, Damage4, isAccuracy: true), SpellActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (Next != MoveType.Spell)
		{
			switch (NextInspiration)
			{
			case InspirationType.White:
				yield return DefendMove(this, GetMove(1), 0, ShieldCount, 0, cast: true, PerformAction.Effect(this, "InspirationW")).AsHiddenIntention(HiddenIntention);
				break;
			case InspirationType.Blue:
				yield return AddCardMove(GetMove(2), Library.CreateCards<KoishiDiscard>(AddCardsCount), AddCardZone.Draw, PerformAction.Effect(this, "InspirationU")).AsHiddenIntention(HiddenIntention);
				break;
			case InspirationType.Black:
			{
				Koishi koishi2 = this;
				string move2 = GetMove(3);
				Type typeFromHandle2 = typeof(Weak);
				int? duration = DebuffDuration;
				PerformAction performAction = PerformAction.Effect(this, "InspirationB");
				yield return koishi2.NegativeMove(move2, typeFromHandle2, null, duration, startAutoDecreasing: false, withSpell: false, performAction).AsHiddenIntention(HiddenIntention);
				break;
			}
			case InspirationType.Red:
			{
				Koishi koishi = this;
				string move = GetMove(4);
				Type typeFromHandle = typeof(Firepower);
				int? level = PowerCount;
				PerformAction performAction = PerformAction.Effect(this, "InspirationR");
				yield return koishi.PositiveMove(move, typeFromHandle, level, null, withSpell: false, performAction).AsHiddenIntention(HiddenIntention);
				break;
			}
			case InspirationType.Green:
				yield return DefendMove(this, GetMove(5), 0, 0, GrazeCount, cast: true, PerformAction.Effect(this, "InspirationG")).AsHiddenIntention(HiddenIntention);
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
			if (CountDown == 1)
			{
				yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
			}
		}
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		foreach (BattleAction item in AttackActions(null, Gun4, Damage4, 1, isAccuracy: true))
		{
			yield return item;
		}
		int spellLevel = SpellLevel + 1;
		SpellLevel = spellLevel;
		yield return new ApplyStatusEffectAction<KoishiUnknown>(this, 1);
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.Spell;
			CountDown = EnemyMoveRng.NextInt(4, 5);
		}
		else
		{
			Last = Next;
			Next = _pool.Without(Last).Sample(EnemyMoveRng);
		}
		PreviousInspiration = NextInspiration;
		NextInspiration = _insPool.Without(PreviousInspiration).Sample(InspirationRng);
	}
}
