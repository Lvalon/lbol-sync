using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal.Drones;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class HetongYinchen : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		Repair
	}

	private bool _chatFlag;

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Repair;
		CountDown = 5;
		ReactBattleEvent(Battle.EnemyDied, OnEnemyDied);
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		HetongYinchen target = this;
		int? duration = Count2;
		yield return new ApplyStatusEffectAction<GuangxueMicai>(target, null, duration);
	}

	private IEnumerable<BattleAction> OnEnemyDied(DieEventArgs arg)
	{
		if (!IsAlive)
		{
			yield break;
		}
		Unit unit = arg.Unit;
		if (!(unit is Drone))
		{
			yield break;
		}
		_chatFlag = !_chatFlag;
		string text = "Chat.HetongYinchen";
		text = ((!_chatFlag) ? (text + 2) : (text + 1));
		string content = string.Format(text.LocalizeWithChar(GameRun), ("Chat." + unit.Id).Localize());
		yield return PerformAction.Chat(this, content, 3f);
		if (AllAliveEnemies.Count((EnemyUnit e) => e is Drone) == 0)
		{
			Next = MoveType.Shoot;
			if (!IsInTurn)
			{
				UpdateTurnMoves();
			}
		}
	}

	private IEnumerable<BattleAction> RepairActions()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		List<EnemyUnit> list = AllAliveEnemies.Where((EnemyUnit enemy) => enemy is Drone).ToList();
		if (list.Count >= 1)
		{
			EnemyUnit target = list.First();
			foreach (EnemyUnit item in list.Where((EnemyUnit enemy) => enemy.MaxHp - enemy.Hp > target.MaxHp - target.Hp))
			{
				target = item;
			}
			yield return PerformAction.Animation(this, "shoot3", 1f, "MetalHit3", 0.8f);
			yield return new ApplyStatusEffectAction<Firepower>(target, Power);
			yield return new HealAction(this, target, Count1);
		}
		else
		{
			yield return new CastBlockShieldAction(this, this, Defend, 0);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Shoot => AttackMove(GetMove(0), Gun1, Damage1), 
			MoveType.Repair => new SimpleEnemyMove(Intention.Repair(), RepairActions()), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
