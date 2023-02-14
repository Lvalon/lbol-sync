using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base;
using LBoL.Base.Extensions;
using LBoL.ConfigData;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy.SeijaItems;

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

	private readonly List<Type> _pool = new List<Type>
	{
		typeof(ShendengSe),
		typeof(HolyGrailSe)
	};

	private const float BuffTime = 1f;

	private MoveType Next { get; set; }

	public int ItemCount { get; private set; }

	private string LastType { get; set; }

	private int MultiShootDamage => 5;

	private int ShootAccuracyDamage => 24;

	private int BigRoundCount { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = ((Difficulty == GameDifficulty.Lunatic) ? MoveType.MultiShoot : MoveType.Start);
		BigRoundCount = 0;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Spell(this, "道具的救世主");
		yield return PerformAction.Animation(this, "spell");
		yield return PerformAction.Effect(this, "GuirenAura", 0f, "GuirenAura", 0f, PerformAction.EffectBehavior.Add);
		Seija target = this;
		int? limit = 300;
		yield return new ApplyStatusEffectAction<LimitedDamage>(target, null, null, null, limit);
		yield return PerformAction.Effect(this, "SeijaExhibitLoop", 0f, null, 0f, PerformAction.EffectBehavior.Add);
		Seija target2 = this;
		GameDifficulty difficulty = GameRun.Difficulty;
		yield return new ApplyStatusEffectAction<SingleJiandaoSe>(target2, (difficulty != GameDifficulty.Lunatic && difficulty != GameDifficulty.Hard) ? 1 : 2, null, null, null, 1f);
		ItemCount = 1;
		if (Difficulty == GameDifficulty.Lunatic)
		{
			yield return BuffByType(_pool);
			ItemCount = 2;
		}
	}

	private IEnumerable<BattleAction> StartActions()
	{
		yield return PerformAction.Spell(this, "天下翻覆");
		yield return PerformAction.Animation(this, "spell", 0.6f);
		yield return BuffByType(_pool);
		ItemCount = 2;
	}

	private IEnumerable<BattleAction> BuffAndClear()
	{
		yield return PerformAction.Spell(this, "逆转攻势");
		yield return PerformAction.Animation(this, "spell", 0.6f);
		yield return PerformAction.Sfx("JingHua");
		List<StatusEffect> list = StatusEffects.Where((StatusEffect se) => se.Type == StatusEffectType.Negative).ToList();
		foreach (StatusEffect item in list)
		{
			yield return new RemoveStatusEffectAction(item);
		}
		switch (ItemCount)
		{
		case 2:
			_pool.Add(typeof(MadokaBowSe));
			_pool.Add(typeof(QiannianShenqiSe));
			yield return BuffByType(_pool);
			break;
		case 3:
			_pool.Add(typeof(InfinityGemsSe));
			_pool.Add(typeof(SakuraWandSe));
			yield return BuffByType(_pool);
			break;
		case 4:
			yield return BuffByType(_pool);
			break;
		case 5:
			yield return BuffByType(_pool);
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

	private BattleAction BuffByType(ICollection<Type> pool)
	{
		Type type = pool.Sample(GameRun.FinalBossRng);
		pool.Remove(type);
		LastType = type.Name;
		return BuffByType(type);
	}

	private BattleAction BuffByType(Type type)
	{
		if (type == typeof(ShendengSe))
		{
			return new ApplyStatusEffectAction<ShendengSe>(this, 3, null, null, null, 1f);
		}
		if (type == typeof(MadokaBowSe))
		{
			return new ApplyStatusEffectAction<MadokaBowSe>(this, 2, null, null, null, 1f);
		}
		if (type == typeof(QiannianShenqiSe))
		{
			int? limit = 10;
			return new ApplyStatusEffectAction<QiannianShenqiSe>(this, null, null, null, limit, 1f);
		}
		return new ApplyStatusEffectAction(type, this, null, null, null, null, 1f);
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
				yield return AttackMove(GetMove(2), GetGunName(2), MultiShootDamage + BigRoundCount, 8, isAccuracy: false, multiGun: false, withSpell: true);
			}
			break;
		}
		case MoveType.ShootAccuracy:
		{
			for (int i = 0; i < attackTimes; i++)
			{
				yield return AttackMove(GetMove(3), GetGunName(1), ShootAccuracyDamage + BigRoundCount * 2, 2, isAccuracy: true, multiGun: false, withSpell: true);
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

	private string GetGunName(int gunIndex)
	{
		string text = LastType + gunIndex;
		if (GunConfig.FromName(text) != null)
		{
			return text;
		}
		return "SingleJiandaoSe" + gunIndex;
	}

	protected override void UpdateMoveCounters()
	{
		Next = Next switch
		{
			MoveType.Start => MoveType.MultiShoot, 
			MoveType.MultiShoot => MoveType.ShootAccuracy, 
			MoveType.ShootAccuracy => MoveType.BuffAndClear, 
			MoveType.BuffAndClear => MoveType.MultiShoot, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
