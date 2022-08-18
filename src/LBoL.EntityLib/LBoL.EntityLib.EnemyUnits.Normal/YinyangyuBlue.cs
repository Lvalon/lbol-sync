using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class YinyangyuBlue : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		Defend
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		if (RootIndex % 2 == 0)
		{
			Next = MoveType.Shoot;
			CountDown = 0;
		}
		else
		{
			Next = MoveType.Defend;
			CountDown = EnemyMoveRng.NextInt(2, 3);
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<AbsorbSpirit>(this, Power);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction<AbsorbSpirit>(this, Power));
	}

	private IEnumerable<BattleAction> DefendActions()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		List<EnemyUnit> list = AllAliveEnemies.Where((EnemyUnit enemy) => enemy != this).ToList();
		EnemyUnit target = this;
		if (list.Count > 0)
		{
			target = list.Sample(EnemyMoveRng);
		}
		yield return new CastBlockShieldAction(this, target, 0, Defend);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Shoot => AttackMove(GetMove(0), Gun1, Damage1), 
			MoveType.Defend => new SimpleEnemyMove(Intention.Defend(), DefendActions()), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = MoveType.Defend;
			CountDown = EnemyMoveRng.NextInt(2, 3);
		}
		else
		{
			Next = MoveType.Shoot;
		}
	}
}
