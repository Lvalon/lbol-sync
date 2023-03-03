using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Other.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal.Ravens;

[UsedImplicitly]
public abstract class Raven : EnemyUnit
{
	private enum MoveType
	{
		Shoot,
		AddCard,
		Graze
	}

	private MoveType Next { get; set; }

	protected virtual bool HasGraze => true;

	private int GrazeCountDown { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		if (RootIndex == 1)
		{
			Raven raven = null;
			foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
			{
				if (allAliveEnemy is Raven raven2)
				{
					raven = raven2;
					break;
				}
			}
			if (raven != null)
			{
				if (raven.Next == MoveType.AddCard)
				{
					Next = MoveType.Shoot;
					CountDown = 1;
				}
				else
				{
					Next = MoveType.AddCard;
				}
			}
			else
			{
				NormalStart();
			}
		}
		else
		{
			NormalStart();
		}
		if (HasGraze)
		{
			GrazeCountDown = EnemyMoveRng.NextInt(1, 3);
		}
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
	}

	private void NormalStart()
	{
		if (EnemyMoveRng.NextInt(0, 1) == 0)
		{
			Next = MoveType.Shoot;
			CountDown = 1;
		}
		else
		{
			Next = MoveType.AddCard;
		}
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction(typeof(Graze), this, Count1);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(new ApplyStatusEffectAction(typeof(Graze), this, Count1));
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Shoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1 + EnemyBattleRng.NextInt(0, 2));
			break;
		case MoveType.AddCard:
			yield return new SimpleEnemyMove(Intention.AddCard(), News());
			CountDown = EnemyMoveRng.NextInt(2, 3);
			break;
		case MoveType.Graze:
			yield return DefendMove(this, GetMove(2), 0, 0, Defend, cast: true, PerformAction.Animation(this, "defend", 0.3f));
			GrazeCountDown = EnemyMoveRng.NextInt(3, 4);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected virtual IEnumerable<BattleAction> News()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Sfx("Raven");
		yield return PerformAction.Animation(this, "shoot3", 0.5f);
		yield return new AddCardsToDiscardAction(Library.CreateCards<AyaNews>(Count2));
	}

	protected override void UpdateMoveCounters()
	{
		int grazeCountDown;
		if (HasGraze)
		{
			grazeCountDown = GrazeCountDown - 1;
			GrazeCountDown = grazeCountDown;
			if (GrazeCountDown <= 0)
			{
				Next = MoveType.Graze;
				return;
			}
		}
		grazeCountDown = CountDown - 1;
		CountDown = grazeCountDown;
		Next = ((CountDown <= 0) ? MoveType.AddCard : MoveType.Shoot);
	}
}
