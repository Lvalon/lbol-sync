using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Tianzi : EnemyUnit
{
	private enum MoveType
	{
		DoubleShoot,
		AttackAndDebuff,
		DefendAndBuff,
		SpellAttack
	}

	private const int EnergyUse = 100;

	private bool _spellBuffShowed;

	private MoveType Next { get; set; }

	private string SpellBuff => GetSpellCardName(1, 2);

	private string SpellAttack => GetSpellCardName(null, 0);

	private int SpellAttackTimes { get; set; }

	private int DebuffCountDown { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.DoubleShoot;
		CountDown = 3;
		DebuffCountDown = 0;
		SpellAttackTimes = 0;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<FlatPeach>(this, Count1);
		yield return new ApplyStatusEffectAction<EnemyEnergy>(this, 0);
	}

	private IEnumerable<BattleAction> DebuffActions()
	{
		PlayerUnit player = Battle.Player;
		int? duration = 2;
		yield return new ApplyStatusEffectAction<Vulnerable>(player, null, duration, null, null, 0f, startAutoDecreasing: false);
		PlayerUnit player2 = Battle.Player;
		duration = 2;
		yield return new ApplyStatusEffectAction<Fragil>(player2, null, duration, null, null, 0f, startAutoDecreasing: false);
	}

	private IEnumerable<BattleAction> SpellBuffActions()
	{
		if (_spellBuffShowed)
		{
			yield return new EnemyMoveAction(this, SpellBuff);
		}
		else
		{
			yield return PerformAction.Spell(this, "无念无想的境界");
			_spellBuffShowed = true;
		}
		yield return PerformAction.Animation(this, "defend", 0.2f);
		Tianzi target = this;
		int? duration = 1;
		yield return new ApplyStatusEffectAction<Invincible>(target, null, duration, null, null, 0.2f);
		yield return new ApplyStatusEffectAction<Firepower>(this, Power, null, null, null, 0.2f);
	}

	private IEnumerable<BattleAction> SpellAttackActions()
	{
		yield return new ApplyStatusEffectAction<EnemyEnergyNegative>(this, 100);
		yield return new DamageAction(this, Battle.Player, DamageInfo.Attack(Damage3 + Count2 * SpellAttackTimes, isAccuracy: true), Gun3);
		int spellAttackTimes = SpellAttackTimes + 1;
		SpellAttackTimes = spellAttackTimes;
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(3), Gun1, Damage1, 2, isAccuracy: false, multiGun: false, withSpell: true);
			break;
		case MoveType.AttackAndDebuff:
			yield return AttackMove(GetMove(4), Gun2, Damage2, 1, isAccuracy: false, multiGun: false, withSpell: true);
			yield return new SimpleEnemyMove(Intention.NegativeEffect(), DebuffActions());
			break;
		case MoveType.DefendAndBuff:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellBuff), SpellBuffActions());
			break;
		case MoveType.SpellAttack:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellAttack, Damage3 + Count2 * SpellAttackTimes, isAccuracy: true), SpellAttackActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		countDown = DebuffCountDown - 1;
		DebuffCountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.DefendAndBuff;
			CountDown = 5;
			return;
		}
		EnemyEnergy statusEffect = GetStatusEffect<EnemyEnergy>();
		if (statusEffect != null && statusEffect.Level >= 100)
		{
			Next = MoveType.SpellAttack;
		}
		else if (DebuffCountDown <= 0)
		{
			Next = MoveType.AttackAndDebuff;
			DebuffCountDown = 4;
		}
		else
		{
			Next = MoveType.DoubleShoot;
		}
	}
}
