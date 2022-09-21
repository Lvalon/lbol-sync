using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Randoms;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.EnemyUnits.Normal;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Kokoro : EnemyUnit
{
	private enum MoveType
	{
		DoubleShoot,
		ShootAddCards,
		ShootDefend,
		Spell
	}

	private readonly RepeatableRandomPool<Type> _maskTypes = new RepeatableRandomPool<Type>
	{
		typeof(MaskRed),
		typeof(MaskGreen),
		typeof(MaskBlue)
	};

	private Type _summonType;

	private int _summonRootIndex;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.DoubleShoot,
			1.2f
		},
		MoveType.ShootAddCards,
		{
			MoveType.ShootDefend,
			0.8f
		}
	};

	private MoveType Next { get; set; }

	private string SpellCard => GetSpellCardName(3, 4);

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.ShootAddCards;
		CountDown = 4;
		_summonType = typeof(MaskBlue);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(TurnEnded, OnTurnEnded);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Chat(this, "Chat.Kokoro1".Localize(), 3f);
	}

	private IEnumerable<BattleAction> OnTurnEnded(UnitEventArgs arg)
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		if (HasStatusEffect<KokoroXi>())
		{
			if (AllAliveEnemies.Count() > 3)
			{
				yield break;
			}
			yield return PerformAction.Animation(this, "shoot3");
			int num = -1;
			for (int i = 0; i < 3; i++)
			{
				_summonRootIndex++;
				_summonRootIndex %= 3;
				if (AllAliveEnemies.All((EnemyUnit enemy) => enemy.RootIndex != _summonRootIndex))
				{
					num = _summonRootIndex;
					break;
				}
			}
			if (num < 0)
			{
				throw new InvalidOperationException("Kokoro trying to summon when there is no place. (3 Mask alive.)");
			}
			yield return new SpawnEnemyAction(this, _summonType, num);
			_summonType = _maskTypes.Without(_summonType).Sample(EnemyMoveRng);
		}
		else if (HasStatusEffect<KokoroNu>())
		{
			foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
			{
				yield return new ApplyStatusEffectAction<Firepower>(allAliveEnemy, GetStatusEffect<KokoroNu>().Level);
			}
		}
		else if (HasStatusEffect<KokoroYou>())
		{
			PlayerUnit player = Battle.Player;
			int? duration = GetStatusEffect<KokoroYou>().Level;
			yield return new ApplyStatusEffectAction<Weak>(player, null, duration, null, null, 0f, startAutoDecreasing: false);
		}
	}

	protected override IEnumerable<BattleAction> AttackActions(string move, string gunName, int damage, int times = 1, bool isAccuracy = false, bool multiGun = false)
	{
		Type newType = Next switch
		{
			MoveType.DoubleShoot => typeof(KokoroXi), 
			MoveType.ShootAddCards => typeof(KokoroNu), 
			MoveType.ShootDefend => typeof(KokoroYou), 
			MoveType.Spell => typeof(KokoroYou), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		StatusEffect statusEffect = StatusEffects.OfType<KokoroQing>().FirstOrDefault();
		if (statusEffect == null)
		{
			yield return new ApplyStatusEffectAction(newType, this, Power);
		}
		else if (statusEffect.GetType() != newType)
		{
			yield return new RemoveStatusEffectAction(statusEffect);
			yield return new ApplyStatusEffectAction(newType, this, Power);
		}
		foreach (BattleAction item in base.AttackActions(move, gunName, damage, times, isAccuracy, multiGun))
		{
			yield return item;
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 3, isAccuracy: false, multiGun: false, withSpell: true);
			break;
		case MoveType.ShootAddCards:
			yield return AttackMove(GetMove(1), Gun2, Damage2, 1, isAccuracy: false, multiGun: false, withSpell: true);
			yield return AddCardMove(null, Library.CreateCards<Xuanguang>((Difficulty != GameDifficulty.Lunatic) ? 1 : 2));
			break;
		case MoveType.ShootDefend:
			yield return AttackMove(GetMove(2), Gun3, Damage2, 1, isAccuracy: false, multiGun: false, withSpell: true);
			yield return DefendMove(this, null, Defend, 0, 0, cast: false);
			break;
		case MoveType.Spell:
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCard, Damage4, 4), AttackActions(SpellCard, Gun4, Damage4, 4));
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
			CountDown = EnemyMoveRng.NextInt(4, 5);
		}
		else
		{
			Next = _pool.Without(Next).Sample(EnemyMoveRng);
		}
	}
}
