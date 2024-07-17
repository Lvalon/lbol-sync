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
using LBoL.EntityLib.StatusEffects.Cirno;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Opponent;

[UsedImplicitly]
public sealed class Cirno : EnemyUnit
{
	private enum MoveType
	{
		MultiShoot,
		ShootDebuff,
		ShootAddCards,
		Defend,
		Spell
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.MultiShoot,
			2f
		},
		MoveType.ShootDebuff,
		MoveType.Defend
	};

	private readonly Dictionary<Type, int> _supportPool = new Dictionary<Type, int>
	{
		{
			typeof(EnemyDayaojing),
			6
		},
		{
			typeof(EnemyLily),
			0
		},
		{
			typeof(EnemyMaid),
			6
		}
	};

	private MoveType Next { get; set; }

	private MoveType Last { get; set; }

	private string SpellCardName
	{
		get
		{
			if (NextBuff == typeof(EnemyDayaojing))
			{
				return GetSpellCardName(4, 5);
			}
			if (NextBuff == typeof(EnemyLarva))
			{
				return GetSpellCardName(4, 6);
			}
			if (NextBuff == typeof(EnemyLily))
			{
				return GetSpellCardName(4, 7);
			}
			if (NextBuff == typeof(EnemyMaid))
			{
				return GetSpellCardName(4, 8);
			}
			return GetSpellCardName(9, 10);
		}
	}

	private int AddCardsCountDown { get; set; }

	private bool HasLily => HasStatusEffect<EnemyLily>();

	private Type NextBuff { get; set; }

	private int NextLevel { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			SetNextBuff();
			_supportPool.Add(typeof(EnemyLarva), 1);
		}
		else
		{
			_supportPool.Add(typeof(EnemyLarva), 1);
			SetNextBuff();
		}
		Next = MoveType.MultiShoot;
		Last = Next;
		CountDown = 4;
		AddCardsCountDown = 1;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			yield return new ApplyStatusEffectAction(NextBuff, this, NextLevel);
			SetNextBuff();
		}
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		if (Difficulty == GameDifficulty.Lunatic)
		{
			React(new ApplyStatusEffectAction(NextBuff, this, NextLevel));
			SetNextBuff();
		}
		React(new ApplyStatusEffectAction<MirrorImage>(this));
	}

	private IEnumerable<BattleAction> CirnoDefend()
	{
		yield return new EnemyMoveAction(this, GetMove(3));
		yield return PerformAction.Animation(this, "defend", 0.5f);
		int num = Defend;
		if (HasLily)
		{
			num += 3;
		}
		yield return new ApplyStatusEffectAction<FrostArmor>(this, num);
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		if (NextBuff == typeof(EnemyDayaojing))
		{
			yield return PerformAction.Spell(this, "冰藤滋生");
			foreach (BattleAction item in AttackActions(null, "CirnoDayao", Damage4, 1, isAccuracy: true))
			{
				yield return item;
			}
		}
		else if (NextBuff == typeof(EnemyLarva))
		{
			yield return PerformAction.Spell(this, "冰鳞滑行");
			foreach (BattleAction item2 in AttackActions(null, "CirnoLarva", Damage4, 1, isAccuracy: true))
			{
				yield return item2;
			}
		}
		else if (NextBuff == typeof(EnemyLily))
		{
			yield return PerformAction.Spell(this, "冰冷的春天");
			foreach (BattleAction item3 in AttackActions(null, "CirnoLily", Damage4, 1, isAccuracy: true))
			{
				yield return item3;
			}
		}
		else if (NextBuff == typeof(EnemyMaid))
		{
			yield return PerformAction.Spell(this, "冰冻飞刀");
			foreach (BattleAction item4 in AttackActions(null, "CirnoKasumi", Damage4, 1, isAccuracy: true))
			{
				yield return item4;
			}
		}
		else
		{
			yield return PerformAction.Spell(this, "完美冻结");
			foreach (BattleAction item5 in AttackActions(null, "CirnoDayao", Damage4, 1, isAccuracy: true))
			{
				yield return item5;
			}
		}
		foreach (BattleAction item6 in RandomBuff())
		{
			yield return item6;
		}
		SetNextBuff();
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, HasLily ? 4 : 3, isAccuracy: false, "Instant", withSpell: true);
			break;
		case MoveType.ShootDebuff:
		{
			yield return AttackMove(GetMove(1), Gun2, Damage2, 1, isAccuracy: false, "Instant", withSpell: true);
			Cirno cirno = this;
			Type typeFromHandle = typeof(Weak);
			int? duration = ((!HasLily) ? 1 : 2);
			yield return cirno.NegativeMove(null, typeFromHandle, null, duration, startAutoDecreasing: false);
			break;
		}
		case MoveType.ShootAddCards:
			yield return AttackMove(GetMove(2), Gun2, Damage3, 1, isAccuracy: false, "Instant", withSpell: true);
			yield return AddCardMove(null, typeof(CirnoFreeze), HasLily ? 3 : 2);
			break;
		case MoveType.Defend:
			yield return new SimpleEnemyMove(Intention.Defend().WithMoveName(GetMove(3)), CirnoDefend());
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
			Next = MoveType.ShootAddCards;
			AddCardsCountDown = EnemyMoveRng.NextInt(3, 4);
		}
		else
		{
			Next = _pool.Without(Last).Sample(EnemyMoveRng);
			Last = Next;
		}
	}

	private void SetNextBuff()
	{
		if (_supportPool.NotEmpty())
		{
			(NextBuff, NextLevel) = _supportPool.Sample(EnemyBattleRng);
			_supportPool.Remove(NextBuff);
		}
		else
		{
			NextBuff = null;
		}
	}

	private IEnumerable<BattleAction> RandomBuff()
	{
		if (NextBuff != null)
		{
			yield return new ApplyStatusEffectAction(NextBuff, this, NextLevel);
			yield return new ApplyStatusEffectAction<Firepower>(this, 1);
		}
		else
		{
			yield return new ApplyStatusEffectAction<Firepower>(this, 2);
		}
	}
}
