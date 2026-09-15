using System;
using System.Collections.Generic;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class HardworkRabbit : EnemyUnit
{
	private enum MoveType
	{
		Attack,
		Buff
	}

	private MoveType Next { get; set; }

	private bool Accuracy => HasStatusEffect<AccuracyModule>();

	private bool MoonBag { get; set; }

	private int BaseDamage { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Attack;
		BaseDamage = Damage1;
		MoonBag = true;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.Player.TurnStarted, OnPlayerTurnStarted);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return new ApplyStatusEffectAction<InvincibleEternal>(this);
		yield return PerformAction.Chat(this, "Chat.HardworkRabbit1".LocalizeWithChar(GameRun), 3f, 0.5f);
	}

	private IEnumerable<BattleAction> OnPlayerTurnStarted(UnitEventArgs arg)
	{
		if (MoonBag)
		{
			if (Battle.HandIsFull)
			{
				yield return new AddCardsToDrawZoneAction(Library.CreateCards<MoonTipsBag>(1), DrawZoneTarget.Top);
			}
			else
			{
				yield return new AddCardsToHandAction(Library.CreateCard<MoonTipsBag>());
			}
			MoonBag = false;
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Attack:
			yield return new SimpleEnemyMove(Intention.Attack(BaseDamage, 2, Accuracy).WithMoveName(GetMove(0)), MoonRabbitMove());
			yield return new SimpleEnemyMove(Intention.Attack(BaseDamage * 2, isAccuracy: true), MoonRabbitAttack());
			break;
		case MoveType.Buff:
			yield return new SimpleEnemyMove(Intention.PositiveEffect().WithMoveName(GetMove(1)), BuffActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	private IEnumerable<BattleAction> MoonRabbitMove()
	{
		yield return new EnemyMoveAction(this, GetMove(0));
	}

	private IEnumerable<BattleAction> MoonRabbitAttack()
	{
		List<DamageAction> damageActions = new List<DamageAction>();
		DamageAction damageAction = new DamageAction(this, Battle.Player, DamageInfo.Attack(BaseDamage, Accuracy), Gun1, GunType.First);
		damageActions.Add(damageAction);
		yield return damageAction;
		if (!Battle.BattleShouldEnd)
		{
			DamageAction damageAction2 = new DamageAction(this, Battle.Player, DamageInfo.Attack(BaseDamage, Accuracy), "Instant", GunType.Middle);
			damageActions.Add(damageAction2);
			yield return damageAction2;
			if (!Battle.BattleShouldEnd)
			{
				DamageAction damageAction3 = new DamageAction(this, Battle.Player, DamageInfo.Attack(BaseDamage * 2, isAccuracy: true), "Instant", GunType.Last);
				damageActions.Add(damageAction3);
				yield return damageAction3;
				yield return new StatisticalTotalDamageAction(damageActions);
				BaseDamage++;
			}
		}
	}

	private IEnumerable<BattleAction> BuffActions()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Animation(this, "shoot3");
		if (!HasStatusEffect<AccuracyModule>() && Battle.Player.HasStatusEffect<Graze>())
		{
			yield return new ApplyStatusEffectAction<AccuracyModule>(this);
		}
		else if (!HasStatusEffect<LightingModule>() && GameRun.BaseDeck.Count <= 20)
		{
			yield return new ApplyStatusEffectAction<LightingModule>(this, 1);
		}
		else if (!HasStatusEffect<PurifyModule>())
		{
			yield return new ApplyStatusEffectAction<PurifyModule>(this, 1);
		}
		else if (!HasStatusEffect<LightingModule>())
		{
			yield return new ApplyStatusEffectAction<LightingModule>(this, 1);
		}
		else if (!HasStatusEffect<AccuracyModule>())
		{
			yield return new ApplyStatusEffectAction<AccuracyModule>(this);
		}
		else
		{
			yield return new ApplyStatusEffectAction<Firepower>(this, Power);
		}
		yield return PerformAction.Chat(this, "Chat.HardworkRabbit2".LocalizeWithChar(GameRun), 3f, 0f, 1f);
	}

	protected override void UpdateMoveCounters()
	{
		Next = (TurnCounter % 3) switch
		{
			0 => MoveType.Attack, 
			1 => MoveType.Buff, 
			2 => MoveType.Attack, 
			_ => Next, 
		};
	}
}
