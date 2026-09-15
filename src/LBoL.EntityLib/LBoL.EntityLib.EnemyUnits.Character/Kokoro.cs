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
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.EnemyUnits.Normal;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Kokoro : EnemyUnit<IKokoroView>
{
	private enum MoveType
	{
		Xi,
		Nu,
		You,
		Renzhen
	}

	private readonly RepeatableRandomPool<Type> _maskTypes = new RepeatableRandomPool<Type>
	{
		typeof(MaskRed),
		typeof(MaskGreen),
		typeof(MaskBlue)
	};

	private Type _summonType;

	private int _summonRootIndex;

	private int _darkPowerCount;

	private readonly RepeatableRandomPool<MoveType> _pool = new RepeatableRandomPool<MoveType>
	{
		{
			MoveType.Xi,
			1.2f
		},
		MoveType.Nu,
		{
			MoveType.You,
			0.8f
		}
	};

	private MoveType Next { get; set; }

	private string SpellCard => GetSpellCardName(3, 4);

	private int DarkPowerDamage => _darkPowerCount * Count1;

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Nu;
		CountDown = 4;
		_summonType = typeof(MaskBlue);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		View?.SetEffect(SkirtColor.Original);
		yield return new ApplyStatusEffectAction<KokoroDarkPower>(this);
		yield return PerformAction.Chat(this, "Chat.Kokoro1".LocalizeWithChar(GameRun), 3f);
	}

	protected override IEnumerable<BattleAction> AttackActions(string move, string gunName, int damage, int times = 1, bool isAccuracy = false, string followGunName = "Instant")
	{
		SkirtColor skirtColor = Next switch
		{
			MoveType.Xi => SkirtColor.Green, 
			MoveType.Nu => SkirtColor.Red, 
			MoveType.You => SkirtColor.Blue, 
			MoveType.Renzhen => SkirtColor.Yellow, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
		yield return new WaitForCoroutineAction(View?.SwitchToFace(skirtColor));
		foreach (BattleAction item in base.AttackActions(move, gunName, damage, times, isAccuracy, followGunName))
		{
			yield return item;
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Xi:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 3, isAccuracy: false, "Instant", withSpell: true);
			yield return new SimpleEnemyMove(Intention.Spawn(), XiActions());
			break;
		case MoveType.Nu:
			yield return AttackMove(GetMove(1), Gun2, Damage2 + EnemyBattleRng.NextInt(0, 2), 1, isAccuracy: false, "Instant", withSpell: true);
			yield return AddCardMove(null, Library.CreateCards<Xuanguang>((Difficulty != GameDifficulty.Lunatic) ? 1 : 2));
			yield return new SimpleEnemyMove(Intention.PositiveEffect(), NuActions());
			break;
		case MoveType.You:
			yield return AttackMove(GetMove(2), Gun3, Damage2 + EnemyBattleRng.NextInt(0, 2), 1, isAccuracy: false, "Instant", withSpell: true);
			yield return DefendMove(this, null, Defend, 0, 0, cast: false);
			yield return new SimpleEnemyMove(Intention.NegativeEffect(), YouActions());
			break;
		case MoveType.Renzhen:
		{
			KokoroDarkPower statusEffect = GetStatusEffect<KokoroDarkPower>();
			if (statusEffect != null)
			{
				_darkPowerCount = statusEffect.Count;
				statusEffect.NotifyActivating();
				statusEffect.Count = 0;
			}
			yield return new SimpleEnemyMove(Intention.SpellCard(SpellCard, Damage4, isAccuracy: true), AttackActions(SpellCard, Gun4, Damage4, 1, isAccuracy: true));
			yield return new SimpleEnemyMove(Intention.KokoroDark(DarkPowerDamage, _darkPowerCount), RenzhenActions());
			break;
		}
		default:
			throw new ArgumentOutOfRangeException();
		}
		int countDown = CountDown;
		if (countDown == 1 || countDown == 2)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown));
		}
	}

	private IEnumerable<BattleAction> XiActions()
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		yield return ClearOld();
		yield return new ApplyStatusEffectAction<KokoroXi>(this);
		if (AllAliveEnemies.Count() > 3)
		{
			yield break;
		}
		yield return PerformAction.Animation(this, "shoot2");
		int num = -1;
		for (int i = 0; i < 3; i++)
		{
			_summonRootIndex++;
			_summonRootIndex %= 3;
			if (!Battle.IsAnyoneInRootIndex(_summonRootIndex))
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

	private IEnumerable<BattleAction> NuActions()
	{
		if (Battle.BattleShouldEnd)
		{
			yield break;
		}
		yield return ClearOld();
		yield return new ApplyStatusEffectAction<KokoroNu>(this, Power);
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			yield return new ApplyStatusEffectAction<Firepower>(allAliveEnemy, Power);
		}
	}

	private IEnumerable<BattleAction> YouActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return ClearOld();
			yield return new ApplyStatusEffectAction<KokoroYou>(this, Power);
			PlayerUnit player = Battle.Player;
			int? duration = Power;
			yield return new ApplyStatusEffectAction<Weak>(player, null, duration, null, null, 0f, startAutoDecreasing: false);
		}
	}

	private IEnumerable<BattleAction> RenzhenActions()
	{
		if (!Battle.BattleShouldEnd)
		{
			yield return ClearOld();
			yield return new ApplyStatusEffectAction<KokoroRenzhen>(this, Count1);
			if (_darkPowerCount != 0)
			{
				DamageAction damageAction = new DamageAction(this, Battle.Player, DamageInfo.Reaction(DarkPowerDamage));
				yield return damageAction;
				yield return new StatisticalTotalDamageAction(new DamageAction[1] { damageAction });
				_darkPowerCount = 0;
			}
		}
	}

	private BattleAction ClearOld()
	{
		KokoroQing kokoroQing = StatusEffects.OfType<KokoroQing>().FirstOrDefault();
		if (kokoroQing == null)
		{
			return null;
		}
		return new RemoveStatusEffectAction(kokoroQing);
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.Renzhen;
			CountDown = EnemyMoveRng.NextInt(4, 5);
		}
		else
		{
			Next = _pool.Without(Next).Sample(EnemyMoveRng);
		}
	}
}
