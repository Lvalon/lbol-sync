using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Seija : EnemyUnit
{
	private enum MoveType
	{
		Start,
		MultiShoot,
		ShootAccuracy,
		BuffAndClear
	}

	private List<Type> lastThree = new List<Type>
	{
		typeof(InfinityGemsSe),
		typeof(SakuraWandSe),
		typeof(HolyGrailSe)
	};

	private MoveType Next { get; set; }

	private int ShendengLevel
	{
		get
		{
			if (Difficulty == GameDifficulty.Lunatic)
			{
				return 3;
			}
			return 2;
		}
	}

	private int ItemCount { get; set; }

	private int MultiShootDamage => 5;

	private int ShootAccuracyDamage => 24;

	private int BigRoundCount { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Start;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		BigRoundCount = 0;
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		Seija target = this;
		int? limit = 300;
		yield return new ApplyStatusEffectAction<LimitedDamage>(target, null, null, null, limit);
		yield return PerformAction.Spell(this, "道具的救世主");
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		yield return PerformAction.Effect(this, "RenzhenAura", 0f, null, 0f, PerformAction.EffectBehavior.Add);
		yield return PerformAction.Effect(this, "SeijaExhibitLoop", 0f, null, 0f, PerformAction.EffectBehavior.Add);
		yield return new ApplyStatusEffectAction<SingleJiandaoSe>(this, (GameRun.Difficulty != GameDifficulty.Lunatic) ? 1 : 2);
		ItemCount = 1;
	}

	private IEnumerable<BattleAction> StartActions()
	{
		yield return PerformAction.Spell(this, "天下翻覆");
		if (EnemyMoveRng.NextInt(0, 1) == 0)
		{
			yield return new ApplyStatusEffectAction<ShendengSe>(this, ShendengLevel);
		}
		else
		{
			yield return new ApplyStatusEffectAction<MadokaBowSe>(this, 2);
		}
	}

	private IEnumerable<BattleAction> BuffAndClear()
	{
		yield return PerformAction.Spell(this, "逆转攻势");
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		yield return PerformAction.Sfx("JingHua");
		List<StatusEffect> list = StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList();
		foreach (StatusEffect item in list)
		{
			yield return new RemoveStatusEffectAction(item);
		}
		switch (ItemCount)
		{
		case 1:
			if (HasStatusEffect<MadokaBowSe>())
			{
				yield return new ApplyStatusEffectAction<ShendengSe>(this, ShendengLevel);
			}
			else
			{
				yield return new ApplyStatusEffectAction<MadokaBowSe>(this, 2);
			}
			break;
		case 2:
		{
			int value = GameRun.Difficulty switch
			{
				GameDifficulty.Hard => 9, 
				GameDifficulty.Lunatic => 8, 
				_ => 10, 
			};
			Seija target = this;
			int? limit = value;
			yield return new ApplyStatusEffectAction<QiannianShenqiSe>(target, null, null, null, limit);
			break;
		}
		case 3:
			lastThree.Shuffle(EnemyMoveRng);
			yield return new ApplyStatusEffectAction(lastThree[0], this);
			break;
		case 4:
			yield return new ApplyStatusEffectAction(lastThree[1], this);
			break;
		case 5:
			yield return new ApplyStatusEffectAction(lastThree[2], this);
			break;
		case 6:
			yield return new ApplyStatusEffectAction<DragonBallSe>(this);
			break;
		}
		int itemCount = ItemCount + 1;
		ItemCount = itemCount;
		itemCount = BigRoundCount + 1;
		BigRoundCount = itemCount;
	}

	private IEnumerable<BattleAction> PlayerLose()
	{
		yield return PerformAction.Spell(this, "实现愿望");
		yield return PerformAction.Animation(this, "shoot3", 0.5f, "FingerSnap", 0.3f);
		yield return new ForceKillAction(this, Battle.Player);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		if (HasStatusEffect<DragonBallSe>())
		{
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 5)), PlayerLose());
			yield break;
		}
		int attackTimes = ((!HasStatusEffect<SakuraWandSe>()) ? 1 : 2);
		switch (Next)
		{
		case MoveType.Start:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 1)), StartActions());
			break;
		case MoveType.MultiShoot:
		{
			for (int i = 0; i < attackTimes; i++)
			{
				yield return AttackMove(GetMove(2), Gun1, MultiShootDamage + BigRoundCount, 8, isAccuracy: false, multiGun: false, withSpell: true);
			}
			break;
		}
		case MoveType.ShootAccuracy:
		{
			for (int i = 0; i < attackTimes; i++)
			{
				yield return AttackMove(GetMove(3), Gun2, ShootAccuracyDamage + BigRoundCount * 2, 2, isAccuracy: true, multiGun: false, withSpell: true);
			}
			break;
		}
		case MoveType.BuffAndClear:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 4)), BuffAndClear());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		switch (TurnCounter % 3)
		{
		case 1:
			Next = MoveType.MultiShoot;
			break;
		case 2:
			Next = MoveType.ShootAccuracy;
			break;
		case 0:
			Next = MoveType.BuffAndClear;
			break;
		}
	}
}
