using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class YaTiangou : EnemyUnit
{
	private enum MoveType
	{
		Attack,
		Graze,
		Buff
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Graze;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<Graze>(this, Defend);
		yield return new ApplyStatusEffectAction<FastAttack>(this, Power);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<Graze>(this, Defend));
		React(new ApplyStatusEffectAction<FastAttack>(this, Power));
	}

	private IEnumerable<BattleAction> GrazeToAll()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Animation(this, "defend", 0.3f);
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			int? level = Defend;
			bool startAutoDecreasing = allAliveEnemy.RootIndex <= RootIndex;
			yield return new ApplyStatusEffectAction<Graze>(allAliveEnemy, level, null, null, null, 0f, startAutoDecreasing);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Attack:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 2, isAccuracy: false, multiGun: false, withSpell: true);
			break;
		case MoveType.Graze:
			yield return new SimpleEnemyMove(Intention.Graze().WithMoveName(GetMove(1)), GrazeToAll());
			break;
		case MoveType.Buff:
			yield return PositiveMove(GetMove(2), typeof(FastAttack), Power / 2, null, withSpell: true);
			yield return AddCardMove(null, typeof(AyaNews), Count1, AddCardZone.Draw);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		int turnCounter = TurnCounter;
		MoveType next;
		if (turnCounter < 3)
		{
			next = turnCounter switch
			{
				1 => MoveType.Attack, 
				2 => MoveType.Buff, 
				_ => Next, 
			};
		}
		else
		{
			MoveType moveType;
			switch ((TurnCounter - 3) % 4)
			{
			case 0:
			case 2:
				moveType = MoveType.Attack;
				break;
			case 1:
				moveType = MoveType.Graze;
				break;
			case 3:
				moveType = MoveType.Buff;
				break;
			default:
				moveType = Next;
				break;
			}
			next = moveType;
		}
		Next = next;
	}
}
