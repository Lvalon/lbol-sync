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
using LBoL.EntityLib.Cards.Other.Enemy;
using LBoL.EntityLib.EnemyUnits.Character.DreamServants;
using LBoL.EntityLib.Exhibits.Common;
using LBoL.EntityLib.JadeBoxes;
using LBoL.EntityLib.StatusEffects.Enemy;

namespace LBoL.EntityLib.EnemyUnits.Character;

[UsedImplicitly]
public sealed class Doremy : EnemyUnit
{
	private enum MoveType
	{
		Sleep,
		Stun,
		Shoot,
		Defend
	}

	private const int AddHp = 50;

	private readonly List<Type> servants = new List<Type>
	{
		typeof(DreamRemilia),
		typeof(DreamAya),
		typeof(DreamJunko),
		typeof(DreamYoumu)
	};

	private MoveType Next { get; set; }

	private int DoremyLevel { get; set; }

	private int MoveCountDown { get; set; }

	private StatusEffect Sleep { get; set; }

	private int DreamTurn { get; set; }

	public bool IsWokeUp { get; private set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Sleep;
		MoveCountDown = 2;
		DreamTurn = 0;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(Battle.BattleEnding, OnBattleEnding);
		ReactBattleEvent(DamageReceived, OnDamageReceived);
		ReactBattleEvent(Battle.CardsAddedToHand, OnCardAdd);
		ReactBattleEvent(Battle.CardsAddedToDiscard, OnCardAdd);
		ReactBattleEvent(Battle.CardsAddedToDrawZone, OnCardAddToDraw);
		ReactBattleEvent(Died, OnDied);
		DoremyLevel = 0;
	}

	private IEnumerable<BattleAction> OnCardAdd(CardsEventArgs arg)
	{
		if (Battle.EnumerateAllCardsButExile().Count((Card card) => card is Nightmare) < 4)
		{
			yield break;
		}
		foreach (Card item in Battle.HandZone.Where((Card card) => card is Nightmare))
		{
			item.NotifyActivating();
		}
		yield return PerformAction.Chat(this, "Chat.DoremyKill".Localize(), 3f, 0f, 3f);
		yield return new ForceKillAction(this, Battle.Player);
	}

	private IEnumerable<BattleAction> OnCardAddToDraw(CardsAddingToDrawZoneEventArgs arg)
	{
		if (Battle.EnumerateAllCardsButExile().Count((Card card) => card is Nightmare) < 4)
		{
			yield break;
		}
		foreach (Card item in Battle.HandZone.Where((Card card) => card is Nightmare))
		{
			item.NotifyActivating();
		}
		yield return PerformAction.Chat(this, "Chat.DoremyKill".Localize(), 3f, 0f, 3f);
		yield return new ForceKillAction(this, Battle.Player);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		yield return PerformAction.Doremy(0, doremyShow: true);
		Doremy target = this;
		int? level = Count2;
		int? count = 3;
		ApplyStatusEffectAction<Sleep> buff = new ApplyStatusEffectAction<Sleep>(target, level, null, count);
		yield return buff;
		Sleep = buff.Args.Effect;
	}

	private IEnumerable<BattleAction> OnBattleEnding(GameEventArgs arg)
	{
		yield return PerformAction.Doremy(0, doremyShow: false);
	}

	private IEnumerable<BattleAction> OnDamageReceived(DamageEventArgs arg)
	{
		if (HasStatusEffect<Sleep>() && arg.DamageInfo.Damage > 0f && !(arg.ActionSource is HeiseBijiben) && !(arg.ActionSource is QuickAct1))
		{
			return AwakeActions(stun: true, !IsInTurn);
		}
		return null;
	}

	private IEnumerable<BattleAction> OnDied(DieEventArgs arg)
	{
		if (!AllAliveEnemies.Any())
		{
			yield break;
		}
		foreach (EnemyUnit allAliveEnemy in AllAliveEnemies)
		{
			yield return new EscapeAction(allAliveEnemy);
		}
	}

	private IEnumerable<BattleAction> SleepActions()
	{
		yield return new EnemyMoveAction(this, GetMove(0));
		yield return PerformAction.Doremy(++DoremyLevel, doremyShow: true);
		GameRun.SetEnemyHpAndMaxHp(Hp + 50, MaxHp + 50, this);
		yield return PerformAction.Effect(this, "DreamDeeper", 0f, "Sleep");
		yield return new ApplyStatusEffectAction<DoremyLevel>(this, 1);
		if (Sleep.Count > 1)
		{
			StatusEffect sleep = Sleep;
			int count = sleep.Count - 1;
			sleep.Count = count;
			if (Sleep.Count == 1)
			{
				yield return new ApplyStatusEffectAction<Sleep>(this, Count2);
				yield return PerformAction.Chat(this, "Chat.DoremySleepLast".Localize(), 3f, 0f, 0f, talk: false);
			}
			else
			{
				yield return PerformAction.Chat(this, "Chat.DoremySleep".Localize(), 2f, 0f, 0f, talk: false);
			}
			yield break;
		}
		foreach (BattleAction item in AwakeActions())
		{
			yield return item;
		}
	}

	private IEnumerable<BattleAction> AwakeActions(bool stun = false, bool updateTurnMove = false)
	{
		Sleep statusEffect = GetStatusEffect<Sleep>();
		yield return new RemoveStatusEffectAction(statusEffect);
		if (Shield > 0)
		{
			yield return new LoseBlockShieldAction(this, 0, Shield);
		}
		Next = (stun ? MoveType.Stun : MoveType.Shoot);
		if (stun)
		{
			yield return PerformAction.Chat(this, "Chat.DoremyAwake".Localize(), 3f, 0f, 0.5f);
		}
		else
		{
			IsWokeUp = true;
		}
		if (DoremyLevel >= 3)
		{
			yield return new ApplyStatusEffectAction<DreamMaster>(this);
			CountDown = 0;
		}
		else
		{
			CountDown = 6 - DoremyLevel;
		}
		if (updateTurnMove)
		{
			UpdateTurnMoves();
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		switch (Next)
		{
		case MoveType.Sleep:
			yield return new SimpleEnemyMove(Intention.Sleep(), SleepActions());
			break;
		case MoveType.Stun:
			yield return new SimpleEnemyMove(Intention.Stun(), new EnemyMoveAction[1]
			{
				new EnemyMoveAction(this, GetMove(1))
			});
			Next = MoveType.Shoot;
			break;
		case MoveType.Shoot:
		{
			if (MoveCountDown == 2)
			{
				yield return AttackMove(GetMove(2), Gun1, (DoremyLevel >= 2) ? (Damage1 + Damage2) : Damage1, 4);
			}
			else
			{
				yield return AttackMove(GetMove(3), Gun2, (DoremyLevel >= 2) ? (Damage3 + Damage4) : Damage3, 1, isAccuracy: true);
			}
			if (HasStatusEffect<DreamMaster>())
			{
				yield return new SimpleEnemyMove(Intention.Spawn(), DreamMasterActions());
			}
			if (DoremyLevel >= 1)
			{
				yield return AddCardMove(null, Library.CreateCards<Nightmare>(1), AddCardZone.Hand);
			}
			int moveCountDown = MoveCountDown - 1;
			MoveCountDown = moveCountDown;
			if (MoveCountDown <= 0)
			{
				Next = MoveType.Defend;
			}
			break;
		}
		case MoveType.Defend:
			yield return DefendMove(this, GetMove(3), 0, (DoremyLevel >= 2) ? (Defend + Count1) : Defend);
			if (HasStatusEffect<DreamMaster>())
			{
				yield return new SimpleEnemyMove(Intention.Spawn(), DreamMasterActions());
			}
			yield return AddCardMove(null, Library.CreateCards<Nightmare>(1), AddCardZone.Hand);
			Next = MoveType.Shoot;
			MoveCountDown = 2;
			break;
		default:
			throw new ArgumentOutOfRangeException();
		}
		if (CountDown > 0)
		{
			yield return new SimpleEnemyMove(Intention.CountDown(CountDown), CountDownActions());
		}
	}

	private IEnumerable<BattleAction> DreamMasterActions()
	{
		if (DreamTurn % servants.Count == 0)
		{
			servants.Shuffle(EnemyBattleRng);
		}
		yield return PerformAction.Animation(this, "shoot3", 0.3f);
		yield return new SpawnEnemyAction(this, servants[DreamTurn % servants.Count], DreamTurn % 2, 0f, 0.3f, isServant: false);
		int dreamTurn = DreamTurn + 1;
		DreamTurn = dreamTurn;
	}

	private IEnumerable<BattleAction> CountDownActions()
	{
		int countDown = CountDown - 1;
		CountDown = countDown;
		if (CountDown <= 0)
		{
			yield return new ApplyStatusEffectAction<DreamMaster>(this);
		}
	}
}
