using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Remilia : EnemyUnit
{
	private enum MoveType
	{
		MultiAttack,
		ShootGraze,
		ShootAccuracy,
		GrazeBuff,
		SpellVampire
	}

	private bool _nextDevil;

	private bool _gungnirSpellShowed;

	private Type _lastSe;

	private Type _nextSe;

	private readonly RepeatableRandomPool<Type> _negativeSePool = new RepeatableRandomPool<Type>
	{
		typeof(Vulnerable),
		typeof(Fragil),
		typeof(Weak)
	};

	private MoveType Next { get; set; }

	private string SpellGungnir => GetSpellCardName(4, 5);

	private string SpellQueen => GetSpellCardName(6, 7);

	private string SpellDevil => GetSpellCardName(8, 9);

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.MultiAttack;
		CountDown = 1;
		_gungnirSpellShowed = false;
		_lastSe = typeof(Vulnerable);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		HandleBattleEvent(DamageReceived, OnDamageReceived);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		Remilia target = this;
		int? limit = 5;
		yield return new ApplyStatusEffectAction<ScarletDestiny>(target, null, null, null, limit);
		yield return new ApplyStatusEffectAction<Graze>(this, 3);
	}

	private void OnDamageReceived(DamageEventArgs args)
	{
		if (!HasStatusEffect<Vampire>() && Hp <= MaxHp / 2)
		{
			if (IsInTurn)
			{
				_nextDevil = true;
				return;
			}
			Next = MoveType.SpellVampire;
			UpdateTurnMoves();
		}
	}

	private IEnumerable<BattleAction> GungnirActions()
	{
		if (_gungnirSpellShowed)
		{
			yield return new EnemyMoveAction(this, SpellGungnir);
		}
		else
		{
			yield return PerformAction.Spell(this, "Spear the Gungnir");
			_gungnirSpellShowed = true;
		}
		foreach (BattleAction item in AttackActions(null, Gun3, Damage3, 1, isAccuracy: true))
		{
			yield return item;
		}
	}

	private IEnumerable<BattleAction> MidnightActions()
	{
		yield return PerformAction.Spell(this, "Queen of Midnight");
		yield return PerformAction.Animation(this, "skill1", 0.5f);
		List<StatusEffect> list = StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList();
		yield return PerformAction.Sfx("JingHua");
		foreach (StatusEffect item in list)
		{
			yield return new RemoveStatusEffectAction(item);
		}
		yield return new ApplyStatusEffectAction<Graze>(this, Defend);
		yield return new ApplyStatusEffectAction<Firepower>(this, Power);
		CountDown = 4;
	}

	private IEnumerable<BattleAction> DevilActions()
	{
		yield return PerformAction.Spell(this, "Scarlet Devil");
		yield return PerformAction.Effect(this, "RenzhenAura", 0f, "RenzhenAura", 0f, PerformAction.EffectBehavior.Add);
		yield return PerformAction.Animation(this, "skill1", 0.5f);
		yield return new HealAction(this, this, 50);
		List<StatusEffect> list = StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList();
		yield return PerformAction.Sfx("JingHua");
		foreach (StatusEffect item in list)
		{
			yield return new RemoveStatusEffectAction(item);
		}
		yield return new ApplyStatusEffectAction<Vampire>(this);
		Remilia target = this;
		int? duration = 1;
		yield return new ApplyStatusEffectAction<Invincible>(target, null, duration);
		yield return new ApplyStatusEffectAction<Firepower>(this, Power);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiAttack:
		{
			_nextSe = _negativeSePool.Without(_lastSe).Sample(EnemyBattleRng);
			_lastSe = _nextSe;
			yield return AttackMove(GetSpellCardName(null, 2), Gun1, Damage1, 4, isAccuracy: false, multiGun: false, withSpell: true);
			Remilia remilia = this;
			Type nextSe = _nextSe;
			int? duration = Count1;
			yield return remilia.NegativeMove(null, nextSe, null, duration, startAutoDecreasing: false);
			break;
		}
		case MoveType.ShootGraze:
			yield return AttackMove(GetSpellCardName(null, 3), Gun2, Damage2, 2, isAccuracy: false, multiGun: false, withSpell: true);
			yield return DefendMove(this, null, 0, 0, Defend, cast: false);
			break;
		case MoveType.ShootAccuracy:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellGungnir, Damage3, isAccuracy: true), GungnirActions());
			break;
		case MoveType.GrazeBuff:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellQueen), MidnightActions());
			CountDown = 5;
			break;
		case MoveType.SpellVampire:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellDevil), DevilActions());
			CountDown = 3;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (CountDown == 1)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
		}
	}

	protected override void UpdateMoveCounters()
	{
		if (_nextDevil)
		{
			Next = MoveType.SpellVampire;
			_nextDevil = false;
			return;
		}
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown < 0)
		{
			Next = MoveType.GrazeBuff;
		}
		else if (CountDown == 0)
		{
			Next = MoveType.ShootAccuracy;
		}
		else
		{
			Next = ((CountDown % 2 != 1) ? MoveType.ShootGraze : MoveType.MultiAttack);
		}
	}
}
