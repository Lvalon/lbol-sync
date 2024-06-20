using System.Collections.Generic;
using LBoL.Base.Extensions;
using LBoL.Core;
using LBoL.Core.Battle;
using LBoL.Core.Battle.BattleActions;
using LBoL.Core.Cards;
using UnityEngine;

namespace LBoL.EntityLib.Cards.Character.Koishi.Inspirations;

public sealed class InspirationCard : Card
{
	public override IEnumerable<BattleAction> OnDraw()
	{
		return EnterHandReactor();
	}

	public override IEnumerable<BattleAction> OnMove(CardZone srcZone, CardZone dstZone)
	{
		if (dstZone != CardZone.Hand)
		{
			return null;
		}
		return EnterHandReactor();
	}

	protected override void OnEnterBattle(BattleController battle)
	{
		if (Zone == CardZone.Hand)
		{
			React((LazySequencedReactor)AddToHandReactor);
		}
		HandleBattleEvent(Battle.Player.TurnStarting, (UnitEventArgs _) =>
		{
			IsReplenish = true;
		});
		HandleBattleEvent(Battle.Player.TurnStarted, (UnitEventArgs _) =>
		{
			IsReplenish = false;
		});
	}

	private IEnumerable<BattleAction> AddToHandReactor()
	{
		NotifyActivating();
		List<DamageAction> list = new List<DamageAction>();
		foreach (BattleAction action in EnterHandReactor())
		{
			yield return action;
			if (action is DamageAction item)
			{
				list.Add(item);
			}
		}
		if (list.NotEmpty())
		{
			yield return new StatisticalTotalDamageAction(list);
		}
	}

	private IEnumerable<BattleAction> EnterHandReactor()
	{
		if (!Battle.BattleShouldEnd)
		{
			if (Zone != CardZone.Hand)
			{
				Debug.LogWarning(Name + " is not in hand.");
			}
			else
			{
				yield return new ExileCardAction(this);
			}
		}
	}
}
