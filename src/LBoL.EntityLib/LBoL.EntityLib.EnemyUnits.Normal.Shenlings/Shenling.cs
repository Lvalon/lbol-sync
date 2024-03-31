using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Basic;

namespace LBoL.EntityLib.EnemyUnits.Normal.Shenlings;

[UsedImplicitly]
public abstract class Shenling : EnemyUnit
{
	private enum MoveType
	{
		DoubleShoot,
		ShootAndBuff
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = ((RootIndex % 2 != 0) ? MoveType.ShootAndBuff : MoveType.DoubleShoot);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	protected virtual IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<Amulet>(this, 1);
		yield return new CastBlockShieldAction(this, this, 0, MaxHp, BlockShieldType.Normal, cast: false);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<Amulet>(this, 1));
		React(new CastBlockShieldAction(this, this, 0, MaxHp, BlockShieldType.Normal, cast: false));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 2);
			break;
		case MoveType.ShootAndBuff:
			yield return AttackMove(GetMove(1), Gun2, Damage2);
			yield return PositiveMove(null, typeof(Firepower), Power);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		Next = ((Next == MoveType.DoubleShoot) ? MoveType.ShootAndBuff : MoveType.DoubleShoot);
	}
}
