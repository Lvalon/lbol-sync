using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Units;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class WaterGirl : EnemyUnit
{
	private enum MoveType
	{
		Attack,
		AttackLarge,
		Debuff
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		CountDown = ((Difficulty == GameDifficulty.Lunatic) ? 1 : EnemyMoveRng.NextInt(1, 2));
		UpdateMoveCounters();
	}

	private IEnumerable<BattleAction> DrownActions()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		yield return new ApplyStatusEffectAction<Drowning>(Battle.Player, Power, null, null, null, 0.4f);
		yield return PerformAction.Chat(this, "Chat.WaterGirl".Localize(), 3f);
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Attack:
			yield return AttackMove(GetMove(0), Gun1, Damage1);
			break;
		case MoveType.AttackLarge:
			yield return AttackMove(GetMove(1), Gun2, Damage2);
			break;
		case MoveType.Debuff:
			yield return new SimpleEnemyMove(Intention.NegativeEffect(), DrownActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			Next = (Battle.Player.HasStatusEffect<Drowning>() ? MoveType.AttackLarge : MoveType.Debuff);
			CountDown = ((GameRun.EnemyMoveRng.NextFloat(0f, 1f) < 0.8f) ? 3 : 2);
		}
		else
		{
			Next = MoveType.Attack;
		}
	}
}
