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
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Character.Sakuya;
using LBoL.EntityLib.StatusEffects.Enemy.Seija;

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
		typeof(SihunYuSe),
		typeof(MadokaBowSe)
	};

	private const float BuffTime = 1f;

	private MoveType Next { get; set; }

	public RandomGen SeijaRng { get; set; }

	public int ItemCount { get; private set; }

	private string LastType { get; set; }

	private int MultiShootDamage => 5;

	private int ShootAccuracyDamage => 24;

	private int BigRoundCount { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = ((Difficulty == GameDifficulty.Lunatic) ? MoveType.MultiShoot : MoveType.Start);
		BigRoundCount = 0;
		SeijaRng = new RandomGen(GameRun.FinalBossSeed);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Spell(this, "道具的救世主");
		yield return PerformAction.Animation(this, "spell");
		yield return PerformAction.Effect(this, "GuirenAura", 0f, "GuirenAura", 0f, PerformAction.EffectBehavior.Add);
		Seija target = this;
		int? limit = 300;
		yield return new ApplyStatusEffectAction<LimitedDamage>(target, null, null, null, limit, 1f);
		yield return PerformAction.Effect(this, "SeijaExhibitManager", 0f, null, 0f, PerformAction.EffectBehavior.Add);
		Seija target2 = this;
		GameDifficulty difficulty = Difficulty;
		yield return new ApplyStatusEffectAction<SingleJiandaoSe>(target2, (difficulty != GameDifficulty.Lunatic && difficulty != GameDifficulty.Hard) ? 1 : 2);
		ItemCount = 1;
		if (Difficulty == GameDifficulty.Lunatic)
		{
			yield return RandomBuff();
			ItemCount = 2;
		}
		if (GameRun.FinalBossInitialDamage > 0)
		{
			Card card = Battle.DrawZone.FirstOrDefault((Card card2) => card2 is SakuyaDetective);
			if (card != null)
			{
				yield return PerformAction.ViewCard(card);
			}
			string gunName = "追查真凶" + (int)MathF.Min(GameRun.FinalBossInitialDamage / 12, 5f);
			yield return new DamageAction(Battle.Player, this, DamageInfo.Reaction(GameRun.FinalBossInitialDamage), gunName);
		}
		List<Card> list = new List<Card>();
		foreach (Card item in Battle.EnumerateAllCardsButExile())
		{
			if (item is SakuyaDetective)
			{
				list.Add(item);
			}
		}
		if (list.Count > 0)
		{
			yield return new ExileManyCardAction(list);
		}
	}

	private IEnumerable<BattleAction> StartActions()
	{
		yield return PerformAction.Spell(this, "天下翻覆");
		yield return PerformAction.Animation(this, "spell", 1f);
		yield return RandomBuff();
		ItemCount = 2;
	}

	private IEnumerable<BattleAction> BuffAndClear()
	{
		yield return PerformAction.Spell(this, "逆转攻势");
		yield return PerformAction.Animation(this, "spell", 1f);
		yield return new CastBlockShieldAction(this, 0, Defend, BlockShieldType.Normal, cast: false);
		switch (ItemCount)
		{
		case 2:
			_pool.Add(typeof(HolyGrailSe));
			_pool.Add(typeof(QiannianShenqiSe));
			yield return RandomBuff();
			break;
		case 3:
			_pool.Add(typeof(InfinityGemsSe));
			_pool.Add(typeof(SakuraWandSe));
			yield return RandomBuff();
			break;
		case 4:
			yield return RandomBuff();
			break;
		case 5:
			yield return RandomBuff();
			break;
		case 6:
			yield return new ApplyStatusEffectAction<DragonBallSe>(this, null, null, null, null, 1f);
			break;
		}
		int itemCount = ItemCount + 1;
		ItemCount = itemCount;
		itemCount = BigRoundCount + 1;
		BigRoundCount = itemCount;
	}

	private BattleAction RandomBuff()
	{
		Type type = _pool.Sample(SeijaRng);
		_pool.Remove(type);
		LastType = type.Name;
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
			int? level = 2;
			int? limit = 10;
			return new ApplyStatusEffectAction<QiannianShenqiSe>(this, level, null, null, limit, 1f);
		}
		return new ApplyStatusEffectAction(type, this, null, null, null, null, 1f);
	}

	private IEnumerable<BattleAction> PlayerLose()
	{
		yield return PerformAction.Spell(this, "实现愿望");
		yield return PerformAction.Animation(this, "skill1", 0.8f);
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
				yield return AttackMove(GetMove(2), GetGunName(2), MultiShootDamage + BigRoundCount, 8, isAccuracy: false, "Instant", withSpell: true);
			}
			break;
		}
		case MoveType.ShootAccuracy:
		{
			for (int i = 0; i < attackTimes; i++)
			{
				yield return AttackMove(GetMove(3), GetGunName(1), ShootAccuracyDamage + BigRoundCount * 2, 2, isAccuracy: true, "Instant", withSpell: true);
			}
			break;
		}
		case MoveType.BuffAndClear:
			yield return new SimpleEnemyMove(Intention.SpellCard(GetSpellCardName(null, 4)), BuffAndClear());
			yield return ClearMove();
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
