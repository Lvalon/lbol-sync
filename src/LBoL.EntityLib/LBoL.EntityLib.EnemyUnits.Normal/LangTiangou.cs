using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class LangTiangou : EnemyUnit
{
	private enum MoveType
	{
		AttackDefend,
		AttackDebuff,
		DoubleAttack
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.AttackDefend;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<PowerByDefense>(this, Power);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<PowerByDefense>(this, Power));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.AttackDefend:
			yield return AttackMove(GetMove(1), Gun2, Damage1, 1, isAccuracy: false, multiGun: false, withSpell: true);
			yield return DefendMove(this, null, Defend, 0, 0, cast: false);
			break;
		case MoveType.AttackDebuff:
		{
			yield return AttackMove(GetMove(2), Gun3, Damage2, 1, isAccuracy: false, multiGun: false, withSpell: true);
			LangTiangou langTiangou = this;
			Type typeFromHandle = typeof(Vulnerable);
			int? duration = Count1;
			yield return langTiangou.NegativeMove(null, typeFromHandle, null, duration, startAutoDecreasing: false);
			break;
		}
		case MoveType.DoubleAttack:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 2, isAccuracy: false, multiGun: true, withSpell: true);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		switch (Next)
		{
		case MoveType.AttackDefend:
			Next = MoveType.AttackDebuff;
			break;
		case MoveType.AttackDebuff:
			Next = ((EnemyMoveRng.NextInt(0, 1) == 0) ? MoveType.DoubleAttack : MoveType.AttackDefend);
			break;
		case MoveType.DoubleAttack:
			Next = MoveType.AttackDefend;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}
}
