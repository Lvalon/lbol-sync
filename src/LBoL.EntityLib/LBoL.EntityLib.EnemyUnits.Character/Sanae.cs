using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Basic;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Sanae : EnemyUnit
{
	private enum MoveType
	{
		MultiShoot,
		ShootAccuracy,
		Heal,
		Spell
	}

	private MoveType Last { get; set; }

	private MoveType Next { get; set; }

	private string MultiShootMove => GetSpellCardName(0, 1);

	private string ShootAccuracyMove => GetSpellCardName(2, 3);

	private string HealMove => GetSpellCardName(4, 5);

	private string Spell => GetSpellCardName(6, 7);

	private int HealCountDown { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Spell;
		Last = MoveType.ShootAccuracy;
		HealCountDown = 0;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Chat(this, "Chat.PerformNotPerfect".Localize(), 3f, 1f);
		yield return new ApplyStatusEffectAction<Curiosity>(this, (Difficulty != GameDifficulty.Lunatic) ? 1 : 2);
		yield return new ApplyStatusEffectAction<Amulet>(this, 3);
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		yield return PerformAction.Spell(this, "灵力掠夺者");
		yield return PerformAction.Animation(this, "defend", 0.5f);
		yield return new ApplyStatusEffectAction<SpiritNegative>(Battle.Player, 2, null, null, null, 0.3f);
		yield return new ApplyStatusEffectAction<Spirit>(this, 2, null, null, null, 0.3f);
		yield return new CastBlockShieldAction(this, Defend, Defend, BlockShieldType.Normal, cast: false);
		CountDown = EnemyMoveRng.NextInt(4, 5);
	}

	private IEnumerable<BattleAction> HealActions()
	{
		yield return new EnemyMoveAction(this, HealMove);
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		yield return new HealAction(this, this, Count1);
		yield return PerformAction.Sfx("JingHua");
		List<StatusEffect> list = StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList();
		foreach (StatusEffect item in list)
		{
			yield return new RemoveStatusEffectAction(item);
		}
		yield return new ApplyStatusEffectAction<Amulet>(this, 2);
		HealCountDown = EnemyMoveRng.NextInt(4, 5);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.MultiShoot:
		{
			yield return AttackMove(MultiShootMove, Gun1, Damage1, 4, isAccuracy: false, multiGun: false, withSpell: true);
			Sanae sanae = this;
			Type typeFromHandle = typeof(Weak);
			int? duration = ((Difficulty == GameDifficulty.Lunatic) ? 3 : 2);
			yield return sanae.NegativeMove(null, typeFromHandle, null, duration);
			break;
		}
		case MoveType.ShootAccuracy:
			yield return AttackMove(ShootAccuracyMove, Gun2, Damage2, 1, isAccuracy: true, multiGun: false, withSpell: true);
			yield return AddCardMove(null, typeof(Yueguang), (Difficulty == GameDifficulty.Lunatic) ? 3 : 2);
			break;
		case MoveType.Heal:
			yield return new SimpleEnemyMove(Intention.Heal().WithMoveName(HealMove), HealActions());
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(Spell), SpellActions());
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
			return;
		}
		if (Hp <= MaxHp / 2)
		{
			countDown = HealCountDown - 1;
			HealCountDown = countDown;
			if (HealCountDown <= 0)
			{
				Next = MoveType.Heal;
				return;
			}
		}
		Next = ((Last == MoveType.MultiShoot) ? MoveType.ShootAccuracy : MoveType.MultiShoot);
		Last = Next;
	}
}
