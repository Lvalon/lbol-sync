using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.EnemyUnits.Normal.Shenlings;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class KanakoLimao : EnemyUnit
{
	private enum MoveType
	{
		DoubleShoot,
		Spawn,
		ShootAndDefend
	}

	private Type _summonType;

	private int _summonRootIndex;

	private bool _summonedOnce;

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.DoubleShoot;
		_summonRootIndex = -1;
		_summonType = ((EnemyBattleRng.NextInt(0, 1) == 0) ? typeof(ShenlingPurple) : typeof(ShenlingWhite));
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Dying, OnDying);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Chat(this, "Chat.Limao1".LocalizeWithChar(GameRun), 3f, 0f, 1f);
		yield return PerformAction.Effect(this, "Bianshen");
		yield return PerformAction.Sfx("Graze");
		yield return PerformAction.TransformModel(this, Id);
		yield return new ApplyStatusEffectAction<LimaoDisguiser>(this, null, null, null, null, 0.5f);
		if (Difficulty != GameDifficulty.Lunatic || !AllAliveEnemies.Any((EnemyUnit enemy) => enemy is SuwakoLimao))
		{
			yield break;
		}
		foreach (BattleAction item in SummonActions())
		{
			yield return item;
		}
	}

	private IEnumerable<BattleAction> OnDying(DieEventArgs arg)
	{
		yield return PerformAction.Effect(this, "Bianshen");
		yield return PerformAction.Sfx("Graze");
		yield return PerformAction.TransformModel(this, "Limao");
		yield return PerformAction.DeathAnimation(this);
	}

	private IEnumerable<BattleAction> SummonActions()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		if (AllAliveEnemies.Count() <= 3)
		{
			yield return PerformAction.Animation(this, "shoot2");
			int num = -1;
			for (int i = 0; i < 4; i++)
			{
				_summonRootIndex++;
				_summonRootIndex %= 4;
				if (!Battle.IsAnyoneInRootIndex(_summonRootIndex))
				{
					num = _summonRootIndex;
					break;
				}
			}
			if (num < 0)
			{
				throw new InvalidOperationException("Kanako trying to summon when there is no place.");
			}
			yield return new SpawnEnemyAction(this, _summonType, num);
			_summonType = ((_summonType == typeof(ShenlingPurple)) ? typeof(ShenlingWhite) : typeof(ShenlingPurple));
		}
		_summonedOnce = true;
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.DoubleShoot:
			yield return AttackMove(GetMove(0), Gun1, Damage1, 2);
			break;
		case MoveType.Spawn:
			yield return new SimpleEnemyMove(Intention.Spawn(), SummonActions());
			if (_summonedOnce)
			{
				yield return PositiveMove(null, typeof(Firepower), Power);
			}
			break;
		case MoveType.ShootAndDefend:
			yield return AttackMove(GetMove(1), Gun2, Damage2);
			yield return DefendMove(this, null, 0, Defend, 0, cast: false);
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		Next = Next switch
		{
			MoveType.DoubleShoot => MoveType.Spawn, 
			MoveType.Spawn => MoveType.ShootAndDefend, 
			MoveType.ShootAndDefend => MoveType.DoubleShoot, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
