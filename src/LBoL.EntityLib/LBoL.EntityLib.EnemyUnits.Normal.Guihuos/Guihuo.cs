using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Character;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Guihuos;

[UsedImplicitly]
public abstract class Guihuo : EnemyUnit
{
	public enum MoveType
	{
		Shoot,
		Debuff,
		Explode
	}

	protected virtual Type DebuffType => typeof(Weak);

	protected virtual string SkillVFX => "GuihuoUskill";

	public MoveType Next { get; set; }

	protected bool NoDebuffMove { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		SetFirstTurn();
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		Guihuo target = this;
		int? level = Count1 + EnemyBattleRng.NextInt(0, Count2);
		int? limit = EnemyMoveRng.NextInt(3, 5);
		yield return new ApplyStatusEffectAction<DeathExplodeCount>(target, level, null, null, limit);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		int num = 0;
		if (spawner is Rin rin && rin.HasStatusEffect<RinAura>())
		{
			num = rin.GetStatusEffect<RinAura>().Level;
		}
		if (this is GuihuoRed)
		{
			NoDebuffMove = true;
		}
		SetFirstTurn();
		React(PerformAction.Sfx("GhostSpawn"));
		React(new ApplyStatusEffectAction<DeathExplodeNotCount>(this, Count1 + EnemyBattleRng.NextInt(0, Count2) + num));
	}

	private void SetFirstTurn()
	{
		if (AllAliveEnemies.Count((EnemyUnit enemy) => enemy is Guihuo) >= 3)
		{
			List<Guihuo> list = new List<Guihuo>();
			foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
			{
				if (allAliveEnemy is Guihuo item)
				{
					list.Add(item);
				}
			}
			if (list.First() != this)
			{
				return;
			}
			list.Shuffle(EnemyMoveRng);
			{
				foreach (var item4 in list.WithIndices())
				{
					int item2 = item4.index;
					Guihuo item3 = item4.elem;
					item3.CountDown = item2 % 3;
					item3.Next = ((item3.CountDown <= 0) ? MoveType.Debuff : MoveType.Shoot);
				}
				return;
			}
		}
		CountDown = EnemyMoveRng.NextInt(0, 2);
		Next = ((CountDown <= 0) ? MoveType.Debuff : MoveType.Shoot);
	}

	private IEnumerable<BattleAction> Explode()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return new ForceKillAction(this, this);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		if (NoDebuffMove && Next == MoveType.Debuff)
		{
			Next = MoveType.Shoot;
		}
		switch (Next)
		{
		case MoveType.Shoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, 2));
			break;
		case MoveType.Debuff:
		{
			Guihuo guihuo = this;
			string move = GetMove(1);
			Type debuffType = DebuffType;
			int? duration = Count2;
			PerformAction performAction = PerformAction.Effect(this, SkillVFX, 0f, "GhostDebuff");
			yield return guihuo.NegativeMove(move, debuffType, null, duration, startAutoDecreasing: false, withSpell: false, performAction);
			CountDown = EnemyBattleRng.NextInt(2, 3);
			break;
		}
		case MoveType.Explode:
			yield return new SimpleEnemyMove(Intention.Explode((HasStatusEffect<DeathExplodeCount>() ? GetStatusEffect<DeathExplodeCount>().Level : GetStatusEffect<DeathExplodeNotCount>().Level) * 2), Explode());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		DeathExplodeCount statusEffect = GetStatusEffect<DeathExplodeCount>();
		if (statusEffect != null && statusEffect.Count == 1)
		{
			Next = MoveType.Explode;
			return;
		}
		int countDown = CountDown - 1;
		CountDown = countDown;
		Next = ((CountDown <= 0) ? MoveType.Debuff : MoveType.Shoot);
	}
}
