using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class SuwakoLimao : EnemyUnit
{
	private enum MoveType
	{
		Start,
		ShootAndDefend,
		Debuff,
		Hex
	}

	private MoveType Next { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Start;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Dying, OnDying);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Effect(this, "Bianshen");
		yield return PerformAction.Sfx("Graze");
		yield return PerformAction.TransformModel(this, Id);
		yield return new ApplyStatusEffectAction<LimaoDisguiser>(this, null, null, null, null, 0.5f);
	}

	public override void OnSpawn(EnemyUnit spawner)
	{
		React(PerformAction.Effect(this, "Bianshen"));
		React(PerformAction.Sfx("Graze"));
		React(PerformAction.TransformModel(this, Id));
		React(new ApplyStatusEffectAction<LimaoDisguiser>(this, null, null, null, null, 0.5f));
	}

	private IEnumerable<BattleAction> OnDying(DieEventArgs arg)
	{
		yield return PerformAction.Effect(this, "Bianshen");
		yield return PerformAction.Sfx("Graze");
		yield return PerformAction.TransformModel(this, "Limao");
		yield return PerformAction.DeathAnimation(this);
	}

	private IEnumerable<BattleAction> StartActions()
	{
		yield return new EnemyMoveAction(this, GetMove(0));
		yield return PerformAction.Chat(this, "Chat.Limao2".LocalizeWithChar(GameRun), 3f, 0f, 1f);
		yield return PerformAction.Animation(this, "shoot2", 0.8f);
		yield return new ApplyStatusEffectAction<SuwakoHex>(this, 1);
	}

	private IEnumerable<BattleAction> DebuffActions()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "shoot3");
		Type typeFromHandle = typeof(Weak);
		PlayerUnit player = Battle.Player;
		int? duration = Count1;
		yield return new ApplyStatusEffectAction(typeFromHandle, player, null, duration, null, null, 0f, startAutoDecreasing: false);
		yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
		Type typeFromHandle2 = typeof(Vulnerable);
		PlayerUnit player2 = Battle.Player;
		duration = Count1;
		yield return new ApplyStatusEffectAction(typeFromHandle2, player2, null, duration, null, null, 0.3f, startAutoDecreasing: false);
		yield return PerformAction.Animation(Battle.Player, "Hit", 0.3f);
	}

	private IEnumerable<BattleAction> HexActions()
	{
		yield return new EnemyMoveAction(this, GetMove(2));
		yield return PerformAction.Animation(this, "shoot2", 0.8f);
		List<Card> cards = Battle.DrawZone.Concat(Battle.HandZone).Concat(Battle.DiscardZone).SampleManyOrAll(Count2, EnemyBattleRng)
			.ToList();
		if (cards.Count <= 0)
		{
			yield break;
		}
		yield return PerformAction.UiSound("Frog");
		foreach (Card item in cards)
		{
			Frog frog = Library.CreateCard<Frog>();
			frog.OriginalCard = item;
			yield return new TransformCardAction(item, frog);
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Start:
			yield return new SimpleEnemyMove(Intention.PositiveEffect(), StartActions());
			break;
		case MoveType.ShootAndDefend:
			yield return AttackMove(GetMove(1), Gun1, Damage1);
			yield return DefendMove(this, null, 0, Defend, 0, cast: false);
			break;
		case MoveType.Debuff:
			yield return new SimpleEnemyMove(Intention.NegativeEffect(), DebuffActions());
			break;
		case MoveType.Hex:
			yield return new SimpleEnemyMove(Intention.Hex(), HexActions());
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
	}

	protected override void UpdateMoveCounters()
	{
		Next = Next switch
		{
			MoveType.Start => MoveType.ShootAndDefend, 
			MoveType.ShootAndDefend => MoveType.Debuff, 
			MoveType.Debuff => MoveType.Hex, 
			MoveType.Hex => MoveType.ShootAndDefend, 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}
}
