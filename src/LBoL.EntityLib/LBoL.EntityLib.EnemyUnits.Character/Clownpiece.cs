using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.EnemyUnits.Normal;
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Clownpiece : EnemyUnit
{
	private enum MoveType
	{
		DoubleShoot,
		ShootAccuracy,
		Spawn
	}

	private int _summonLevel;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		MoveType.DoubleShoot,
		MoveType.ShootAccuracy
	};

	private MoveType Next { get; set; }

	private string Spell => GetSpellCardName(null, 2);

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Spawn;
		_summonLevel = ((GameRun.Difficulty == GameDifficulty.Lunatic) ? 1 : 0);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<LunaticTorch>(this);
		yield return new CastBlockShieldAction(this, this, 0, Count1, BlockShieldType.Normal, cast: false);
	}

	private IEnumerable<BattleAction> SpellActions()
	{
		yield return PerformAction.Animation(this, "spell");
		yield return PerformAction.Spell(this, "妖精大暴走");
		List<Type> list = _summonLevel switch
		{
			0 => new List<Type>
			{
				typeof(BlackFairy),
				typeof(WhiteFairy),
				typeof(WhiteFairy)
			}, 
			1 => new List<Type>
			{
				typeof(WhiteFairy),
				typeof(BlackFairy),
				typeof(BlackFairy)
			}, 
			_ => new List<Type>
			{
				typeof(BlackFairy),
				typeof(BlackFairy),
				typeof(BlackFairy)
			}, 
		};
		int i;
		for (i = 0; i < 3; i++)
		{
			List<EnemyUnit> list2 = AllAliveEnemies.Where((EnemyUnit enemy) => enemy.RootIndex == i).ToList();
			if (list2.Count > 0)
			{
				yield return new HealAction(this, list2.First(), 999);
			}
			else
			{
				yield return new SpawnEnemyAction(this, list[i], i);
			}
		}
		_summonLevel++;
		CountDown = 4;
		string text = "Chat.Clownpiece";
		text += UnityEngine.Random.Range(1, 4);
		yield return PerformAction.Chat(this, text.LocalizeWithChar(GameRun), 3f, 0f, 1f);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 3);
			yield return AddCardMove(null, Library.CreateCards<LBoL.EntityLib.Cards.Enemy.Lunatic>(1), AddCardZone.Draw);
			break;
		case MoveType.ShootAccuracy:
			yield return AttackMove(GetMove(1), Gun2, Damage2, 1, isAccuracy: true);
			yield return AddCardMove(null, Library.CreateCards<LBoL.EntityLib.Cards.Enemy.Lunatic>(1), AddCardZone.Draw);
			break;
		case MoveType.Spawn:
			yield return new SimpleEnemyMove(Intention.SpellCard(Spell), SpellActions());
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
		int countDown = CountDown - 1;
		CountDown = countDown;
		Next = ((CountDown <= 0) ? MoveType.Spawn : _pool.Sample(EnemyMoveRng));
	}
}
