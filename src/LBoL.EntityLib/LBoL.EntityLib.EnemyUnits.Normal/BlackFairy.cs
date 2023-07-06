using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class BlackFairy : EnemyUnit
{
	private enum MoveType
	{
		ShootCards,
		ShootAccuracy,
		DefendBuff
	}

	private MoveType Next { get; set; }

	private int HighDamageTurn { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		EnterBattle();
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private void EnterBattle()
	{
		Next = MoveType.ShootCards;
		CountDown = ((RootIndex % 2 == 0) ? 2 : 3);
		HighDamageTurn = 1;
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new CastBlockShieldAction(this, this, 0, Count1, BlockShieldType.Normal, cast: false);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		EnterBattle();
		if (spawner is Clownpiece)
		{
			React(new ApplyStatusEffectAction<LBoL.EntityLib.StatusEffects.Enemy.Lunatic>(this));
		}
		React(new CastBlockShieldAction(this, this, 0, Count1, BlockShieldType.Normal, cast: false));
	}

	private IEnumerable<BattleAction> BuffActions()
	{
		if (HasStatusEffect<LBoL.EntityLib.StatusEffects.Enemy.Lunatic>())
		{
			yield return new ApplyStatusEffectAction<Firepower>(this, Power);
		}
		else
		{
			yield return new ApplyStatusEffectAction<LBoL.EntityLib.StatusEffects.Enemy.Lunatic>(this);
		}
		CountDown = EnemyMoveRng.NextInt(4, 5);
		HighDamageTurn = EnemyMoveRng.NextInt(1, 3);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		if (!HasStatusEffect<LBoL.EntityLib.StatusEffects.Enemy.Lunatic>())
		{
			switch (Next)
			{
			case MoveType.ShootCards:
				yield return AttackMove(GetMove(0), Gun1, Damage1);
				yield return AddCardMove(null, Library.CreateCards<BlackResidue>(1));
				break;
			case MoveType.ShootAccuracy:
				yield return AttackMove(GetMove(1), Gun2, Damage2, 2, isAccuracy: true);
				break;
			case MoveType.DefendBuff:
				yield return DefendMove(this, GetMove(2), Defend);
				yield return new SimpleEnemyMove(Intention.PositiveEffect(), BuffActions());
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
		else
		{
			switch (Next)
			{
			case MoveType.ShootCards:
				yield return AttackMove(GetMove(0), Gun3, Damage1);
				yield return AddCardMove(null, Library.CreateCards<BlackResidue>(2));
				break;
			case MoveType.ShootAccuracy:
				yield return AttackMove(GetMove(1), Gun4, Damage2 + Power, 2, isAccuracy: true);
				break;
			case MoveType.DefendBuff:
				yield return DefendMove(this, GetMove(2), 0, Defend);
				yield return new SimpleEnemyMove(Intention.PositiveEffect(), BuffActions());
				break;
			default:
				throw new ArgumentOutOfRangeException();
			}
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.DefendBuff;
		}
		else if (CountDown == HighDamageTurn)
		{
			Next = MoveType.ShootAccuracy;
		}
		else
		{
			Next = MoveType.ShootCards;
		}
	}
}
