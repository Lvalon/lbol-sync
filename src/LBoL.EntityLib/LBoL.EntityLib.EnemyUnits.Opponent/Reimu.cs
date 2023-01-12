using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Others;

namespace LBoL.EntityLib.EnemyUnits.Opponent;

[UsedImplicitly]
public sealed class Reimu : EnemyUnit
{
	private enum MoveType
	{
		MultiShoot,
		ShootAccuracy,
		ShootDebuff,
		Defend,
		Summon,
		SpellShoot
	}

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.MultiShoot,
			2f
		},
		{
			MoveType.ShootAccuracy,
			2f
		},
		MoveType.ShootDebuff
	};

	private bool _summonTwoBalls;

	private int _summonTimes;

	private int _defendCount;

	private string SpellCard => GetSpellCardName(5, 6);

	private MoveType LastAttack { get; set; }

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		LastAttack = MoveType.ShootAccuracy;
		Next = MoveType.ShootAccuracy;
		CountDown = 5;
		_defendCount = 2;
		_summonTimes = 0;
		_summonTwoBalls = Difficulty == GameDifficulty.Lunatic;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new CastBlockShieldAction(this, 0, Defend, BlockShieldType.Normal, cast: false);
		yield return new ApplyStatusEffectAction<Amulet>(this, 1);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new CastBlockShieldAction(this, 0, Defend, BlockShieldType.Normal, cast: false));
		React(new ApplyStatusEffectAction<Amulet>(this, 1));
		React(new ApplyStatusEffectAction<MirrorImage>(this));
	}

	private IEnumerable<BattleAction> HakureiDefend()
	{
		yield return new EnemyMoveAction(this, GetMove(3));
		yield return new CastBlockShieldAction(this, 0, Defend - EnemyBattleRng.NextInt(0, 2));
		if (!HasStatusEffect<Amulet>())
		{
			yield return new ApplyStatusEffectAction<Amulet>(this, 1);
		}
	}

	private IEnumerable<BattleAction> SummonActions()
	{
		yield return new EnemyMoveAction(this, GetMove(4));
		yield return PerformAction.Animation(this, "shoot2", 0.5f);
		if (_summonTwoBalls)
		{
			yield return new SpawnEnemyAction<YinyangyuRed>(this, 0);
			yield return new SpawnEnemyAction<YinyangyuBlue>(this, 1);
			_summonTimes += 2;
			yield break;
		}
		switch (_summonTimes)
		{
		case 0:
			yield return new SpawnEnemyAction<YinyangyuRed>(this, 0);
			break;
		case 1:
			yield return new SpawnEnemyAction<YinyangyuBlue>(this, 1);
			break;
		}
		_summonTimes++;
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		foreach (BattleAction item in AttackActions(SpellCard, Gun4, Damage4, 3, isAccuracy: true))
		{
			yield return item;
		}
		yield return new ApplyStatusEffectAction<Firepower>(this, Power);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 4, isAccuracy: false, multiGun: false, withSpell: true);
			break;
		case MoveType.ShootAccuracy:
		{
			yield return AttackMove(GetMove(1), Gun2, Damage2, 1, isAccuracy: true, multiGun: false, withSpell: true);
			Reimu reimu2 = this;
			Type typeFromHandle2 = typeof(Weak);
			int? duration = 1;
			yield return reimu2.NegativeMove(null, typeFromHandle2, null, duration, startAutoDecreasing: false);
			break;
		}
		case MoveType.ShootDebuff:
		{
			yield return AttackMove(GetMove(2), Gun3, Damage3, 1, isAccuracy: false, multiGun: false, withSpell: true);
			Reimu reimu = this;
			Type typeFromHandle = typeof(Fengyin);
			int? duration = 1;
			yield return reimu.NegativeMove(null, typeFromHandle, null, duration, startAutoDecreasing: false);
			break;
		}
		case MoveType.Defend:
			yield return new SimpleEnemyMove(Intention.Defend().WithMoveName(GetMove(3)), HakureiDefend());
			break;
		case MoveType.Summon:
			yield return new SimpleEnemyMove(Intention.Spawn().WithMoveName(GetMove(4)), SummonActions());
			break;
		case MoveType.SpellShoot:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCard, Damage4, 3, isAccuracy: true), SpellActions());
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
			Next = MoveType.SpellShoot;
			CountDown = EnemyMoveRng.NextInt(5, 6);
			return;
		}
		if (_summonTimes == 1 || (_summonTimes == 0 && (Hp <= MaxHp / 2 || TurnCounter >= 8)))
		{
			Next = MoveType.Summon;
			return;
		}
		_defendCount--;
		if (_defendCount <= 0 && Shield == 0)
		{
			Next = MoveType.Defend;
			_defendCount = 4;
		}
		else
		{
			Next = _pool.Without(LastAttack).Sample(EnemyMoveRng);
			LastAttack = Next;
		}
	}
}
