using System;
using System.Collections.Generic;
using System.Linq;
using JetBrains.Annotations;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using LBoL.Core.StatusEffects;
using LBoL.Core.Units;
using LBoL.EntityLib.Cards.Enemy;
using LBoL.EntityLib.StatusEffects.Enemy;
using UnityEngine;

namespace LBoL.EntityLib.EnemyUnits.Normal;

[UsedImplicitly]
public sealed class FraudRabbit : EnemyUnit
{
	private enum MoveType
	{
		Start,
		Debuff,
		WannaEscape,
		Escape
	}

	private bool _escaping;

	private MoveType Next { get; set; }

	private bool DebuffType { get; set; }

	protected override void OnEnterBattle(BattleController battle)
	{
		Next = MoveType.Start;
		ReactBattleEvent(Battle.BattleStarted, OnBattleStarted);
		ReactBattleEvent(TurnStarted, OnTurnStarted);
		ReactBattleEvent(Died, OnDied);
	}

	private IEnumerable<BattleAction> OnBattleStarted(GameEventArgs arg)
	{
		DebuffType = EnemyBattleRng.NextInt(0, 1) == 0;
		Type typeFromHandle = typeof(PhoneBillSe);
		FraudRabbit target = this;
		int? level = Power;
		int? count = 0;
		yield return new ApplyStatusEffectAction(typeFromHandle, target, level, null, count);
	}

	private IEnumerable<BattleAction> OnTurnStarted(UnitEventArgs arg)
	{
		if (!_escaping && Next != MoveType.Start)
		{
			if (AllAliveEnemies.Count() == 1)
			{
				yield return PerformAction.Chat(this, "Chat.FraudRabbitOnlyOne".LocalizeWithChar(GameRun), 3f);
				_escaping = true;
			}
			else if (GameRun.Money == 0)
			{
				yield return PerformAction.Chat(this, "Chat.FraudRabbitNoMoney".LocalizeWithChar(GameRun), 3f);
				_escaping = true;
			}
			else if (TurnCounter >= 4)
			{
				yield return PerformAction.Chat(this, "Chat.FraudRabbitLongTurn".LocalizeWithChar(GameRun), 3f);
				_escaping = true;
			}
		}
	}

	protected override IEnumerable<IEnemyMove> GetTurnMoves()
	{
		yield return Next switch
		{
			MoveType.Start => new SimpleEnemyMove(Intention.AddCard(), Start()), 
			MoveType.Debuff => new SimpleEnemyMove(Intention.NegativeEffect(), Debuff()), 
			MoveType.WannaEscape => DefendMove(this, GetMove(2), 0, 0, Defend, cast: true, PerformAction.Animation(this, "defend", 0.3f)), 
			MoveType.Escape => new SimpleEnemyMove(Intention.Escape(), EscapeActions()), 
			_ => throw new ArgumentOutOfRangeException(), 
		};
	}

	private IEnumerable<BattleAction> Start()
	{
		yield return new EnemyMoveAction(this, GetMove(0));
		yield return PerformAction.Animation(this, "shoot3", 0.3f, "PhoneCall", 0.1f);
		char c = '1';
		if (UnityEngine.Random.Range(0f, 1f) > 0.5f)
		{
			c = '2';
		}
		yield return PerformAction.Chat(this, ("Chat.FraudRabbitStart" + c).LocalizeWithChar(GameRun), 3f);
		yield return new AddCardsToHandAction(Library.CreateCards<Payment>(1));
		int money = Math.Min(GetStatusEffect<PhoneBillSe>().Level, GameRun.Money);
		yield return new LoseMoneyAction(money);
		GetStatusEffect<PhoneBillSe>().Count += money;
	}

	private IEnumerable<BattleAction> Debuff()
	{
		yield return new EnemyMoveAction(this, GetMove(1));
		yield return PerformAction.Animation(this, "shoot3", 0.3f, "PhoneCall", 0.1f);
		Type type = (DebuffType ? typeof(TempFirepowerNegative) : typeof(TempSpiritNegative));
		yield return new ApplyStatusEffectAction(type, Battle.Player, Count1);
		DebuffType = !DebuffType;
		int money = Math.Min(GetStatusEffect<PhoneBillSe>().Level, GameRun.Money);
		yield return new LoseMoneyAction(money);
		GetStatusEffect<PhoneBillSe>().Count += money;
	}

	private IEnumerable<BattleAction> EscapeActions()
	{
		yield return new EnemyMoveAction(this, GetMove(3));
		yield return new EscapeAction(this);
		List<Card> list = (from c in Battle.EnumerateAllCards()
			where c is Payment && c.Zone != CardZone.Exile
			select c).ToList();
		if (list.Count > 1)
		{
			Debug.LogError("Multiple Payment exists");
			Card card = list.First();
			yield return new ExileCardAction(card);
		}
		else if (list.Count == 1)
		{
			Card card2 = list.First();
			yield return new ExileCardAction(card2);
		}
	}

	private IEnumerable<BattleAction> OnDied(DieEventArgs arg)
	{
		List<Card> list = (from c in Battle.EnumerateAllCards()
			where c is Payment && c.Zone != CardZone.Exile
			select c).ToList();
		if (list.Count > 1)
		{
			Debug.LogError("Multiple Payment exists");
			Card card = list.First();
			yield return new ExileCardAction(card);
		}
		else if (list.Count == 1)
		{
			Card card2 = list.First();
			yield return new ExileCardAction(card2);
		}
	}

	protected override void UpdateMoveCounters()
	{
		if (_escaping)
		{
			Next = ((Next == MoveType.WannaEscape) ? MoveType.Escape : MoveType.WannaEscape);
		}
		else
		{
			Next = MoveType.Debuff;
		}
	}
}
